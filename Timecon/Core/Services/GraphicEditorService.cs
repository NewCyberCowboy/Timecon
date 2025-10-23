using System.Drawing.Imaging;
using System.Text.Json;
using Timecon.Core.Models;

namespace Timecon.Core.Services
{
    public class GraphicEditorService
    {
        private readonly string _sessionPath;
        private GraphicEditorSession _session;

        public GraphicEditorService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appDataPath, "Timecon");
            Directory.CreateDirectory(appFolder);
            _sessionPath = Path.Combine(appFolder, "graphic_editor_session.json");

            LoadSession();
        }

        public GraphicEditorSession GetSession() => _session;

        public void SaveSession()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_session, options);
                File.WriteAllText(_sessionPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения сессии: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSession()
        {
            try
            {
                if (File.Exists(_sessionPath))
                {
                    string json = File.ReadAllText(_sessionPath);
                    _session = JsonSerializer.Deserialize<GraphicEditorSession>(json) ?? new GraphicEditorSession();
                }
                else
                {
                    _session = new GraphicEditorSession();
                    SaveSession();
                }
            }
            catch (Exception)
            {
                _session = new GraphicEditorSession();
            }
        }

        public GraphicDocument CreateNewDocument(int width = 800, int height = 600)
        {
            var doc = new GraphicDocument
            {
                FileName = $"Новый рисунок {_session.OpenDocuments.Count + 1}",
                Width = width,
                Height = height
            };

            // Создаем базовый слой
            var baseLayer = new CanvasLayer { Name = "Фон" };
            doc.Layers.Add(baseLayer);
            doc.ActiveLayerIndex = 0;

            _session.OpenDocuments.Add(doc);
            _session.ActiveDocumentIndex = _session.OpenDocuments.Count - 1;
            SaveSession();

            return doc;
        }

        public void InitializeLayer(CanvasLayer layer, int width, int height)
        {
            if (layer.Bitmap == null)
            {
                layer.Bitmap = new Bitmap(width, height);
                layer.Graphics = Graphics.FromImage(layer.Bitmap);
                layer.Graphics.Clear(Color.Transparent);
                layer.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                layer.Graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            }
        }

        public CanvasLayer AddLayer(GraphicDocument doc, string name = "Новый слой")
        {
            var newLayer = new CanvasLayer { Name = name };
            doc.Layers.Add(newLayer);
            doc.ActiveLayerIndex = doc.Layers.Count - 1;
            InitializeLayer(newLayer, doc.Width, doc.Height);
            SaveSession();
            return newLayer;
        }

        public void RemoveLayer(GraphicDocument doc, int layerIndex)
        {
            if (doc.Layers.Count > 1 && layerIndex >= 0 && layerIndex < doc.Layers.Count)
            {
                // Не даем удалить последний слой
                if (doc.Layers.Count == 1) return;

                var layer = doc.Layers[layerIndex];
                layer.Bitmap?.Dispose();
                layer.Graphics?.Dispose();
                doc.Layers.RemoveAt(layerIndex);

                // Корректируем активный индекс
                if (doc.ActiveLayerIndex >= doc.Layers.Count)
                {
                    doc.ActiveLayerIndex = doc.Layers.Count - 1;
                }
                SaveSession();
            }
        }

        public void MoveLayerUp(GraphicDocument doc, int layerIndex)
        {
            if (layerIndex > 0 && layerIndex < doc.Layers.Count)
            {
                var layer = doc.Layers[layerIndex];
                doc.Layers.RemoveAt(layerIndex);
                doc.Layers.Insert(layerIndex - 1, layer);

                if (doc.ActiveLayerIndex == layerIndex)
                    doc.ActiveLayerIndex = layerIndex - 1;

                SaveSession();
            }
        }

        public void MoveLayerDown(GraphicDocument doc, int layerIndex)
        {
            if (layerIndex >= 0 && layerIndex < doc.Layers.Count - 1)
            {
                var layer = doc.Layers[layerIndex];
                doc.Layers.RemoveAt(layerIndex);
                doc.Layers.Insert(layerIndex + 1, layer);

                if (doc.ActiveLayerIndex == layerIndex)
                    doc.ActiveLayerIndex = layerIndex + 1;

                SaveSession();
            }
        }

        public CanvasLayer? DuplicateLayer(GraphicDocument doc, int layerIndex)
        {
            if (layerIndex >= 0 && layerIndex < doc.Layers.Count)
            {
                var originalLayer = doc.Layers[layerIndex];
                var newLayer = originalLayer.Clone();

                // Копируем содержимое bitmap
                if (originalLayer.Bitmap != null)
                {
                    newLayer.Bitmap = new Bitmap(originalLayer.Bitmap);
                    newLayer.Graphics = Graphics.FromImage(newLayer.Bitmap);
                }

                doc.Layers.Insert(layerIndex + 1, newLayer);
                doc.ActiveLayerIndex = layerIndex + 1;
                SaveSession();
                return newLayer;
            }
            return null;
        }

        public void MergeLayers(GraphicDocument doc, int sourceIndex, int targetIndex)
        {
            if (sourceIndex >= 0 && targetIndex >= 0 &&
                sourceIndex < doc.Layers.Count && targetIndex < doc.Layers.Count &&
                sourceIndex != targetIndex)
            {
                var sourceLayer = doc.Layers[sourceIndex];
                var targetLayer = doc.Layers[targetIndex];

                if (sourceLayer.Bitmap != null && targetLayer.Bitmap != null && targetLayer.Graphics != null)
                {
                    // Рисуем sourceLayer на targetLayer с учетом прозрачности
                    var attributes = new ImageAttributes();
                    var colorMatrix = new ColorMatrix
                    {
                        Matrix33 = sourceLayer.Opacity
                    };
                    attributes.SetColorMatrix(colorMatrix);

                    targetLayer.Graphics.DrawImage(
                        sourceLayer.Bitmap,
                        new Rectangle(0, 0, sourceLayer.Bitmap.Width, sourceLayer.Bitmap.Height),
                        0, 0, sourceLayer.Bitmap.Width, sourceLayer.Bitmap.Height,
                        GraphicsUnit.Pixel,
                        attributes
                    );

                    // Удаляем sourceLayer
                    RemoveLayer(doc, sourceIndex);
                }
            }
        }

        public bool SaveDocument(GraphicDocument doc, string filePath)
        {
            try
            {
                // Создаем финальное изображение из всех слоев
                using (var finalImage = new Bitmap(doc.Width, doc.Height))
                using (var g = Graphics.FromImage(finalImage))
                {
                    g.Clear(Color.White);

                    // Рисуем все видимые слои
                    foreach (var layer in doc.Layers.Where(l => l.IsVisible && l.Bitmap != null))
                    {
                        if (layer.Opacity < 1.0f)
                        {
                            var attributes = new ImageAttributes();
                            var colorMatrix = new ColorMatrix { Matrix33 = layer.Opacity };
                            attributes.SetColorMatrix(colorMatrix);

                            g.DrawImage(
                                layer.Bitmap,
                                new Rectangle(0, 0, doc.Width, doc.Height),
                                0, 0, doc.Width, doc.Height,
                                GraphicsUnit.Pixel,
                                attributes
                            );
                        }
                        else
                        {
                            g.DrawImage(layer.Bitmap, 0, 0);
                        }
                    }

                    // Определяем формат по расширению
                    var format = GetImageFormat(filePath);
                    finalImage.Save(filePath, format);
                }

                doc.FilePath = filePath;
                doc.FileName = Path.GetFileName(filePath);
                doc.IsModified = false;

                // Добавляем в недавние файлы
                if (!_session.RecentFiles.Contains(filePath))
                {
                    _session.RecentFiles.Insert(0, filePath);
                    if (_session.RecentFiles.Count > 10)
                        _session.RecentFiles.RemoveAt(10);
                }

                SaveSession();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public GraphicDocument? OpenDocument(string filePath)
        {
            try
            {
                using (var image = Image.FromFile(filePath))
                {
                    var doc = new GraphicDocument
                    {
                        FilePath = filePath,
                        FileName = Path.GetFileName(filePath),
                        Width = image.Width,
                        Height = image.Height
                    };

                    // Создаем слой с загруженным изображением
                    var layer = new CanvasLayer { Name = "Изображение" };
                    InitializeLayer(layer, image.Width, image.Height);

                    // Копируем изображение в слой
                    using (var g = Graphics.FromImage(layer.Bitmap))
                    {
                        g.DrawImage(image, 0, 0, image.Width, image.Height);
                    }

                    doc.Layers.Add(layer);
                    doc.ActiveLayerIndex = 0;

                    _session.OpenDocuments.Add(doc);
                    _session.ActiveDocumentIndex = _session.OpenDocuments.Count - 1;

                    // Добавляем в недавние файлы
                    if (!_session.RecentFiles.Contains(filePath))
                    {
                        _session.RecentFiles.Insert(0, filePath);
                        if (_session.RecentFiles.Count > 10)
                            _session.RecentFiles.RemoveAt(10);
                    }

                    SaveSession();
                    return doc;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public void ResizeDocument(GraphicDocument doc, int newWidth, int newHeight)
        {
            try
            {
                foreach (var layer in doc.Layers)
                {
                    if (layer.Bitmap != null)
                    {
                        var newBitmap = new Bitmap(newWidth, newHeight);
                        using (var g = Graphics.FromImage(newBitmap))
                        {
                            g.Clear(Color.Transparent);
                            g.DrawImage(layer.Bitmap, 0, 0, newWidth, newHeight);
                        }

                        layer.Bitmap?.Dispose();
                        layer.Graphics?.Dispose();

                        layer.Bitmap = newBitmap;
                        layer.Graphics = Graphics.FromImage(newBitmap);
                        layer.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    }
                }

                doc.Width = newWidth;
                doc.Height = newHeight;
                doc.IsModified = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения размера: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private ImageFormat GetImageFormat(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".png" => ImageFormat.Png,
                ".bmp" => ImageFormat.Bmp,
                ".gif" => ImageFormat.Gif,
                ".tiff" or ".tif" => ImageFormat.Tiff,
                _ => ImageFormat.Png
            };
        }
    }
}