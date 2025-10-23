using System.Text.Json.Serialization;

namespace Timecon.Core.Models
{
   

    public class GraphicDocument
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = "Новый рисунок";

        [JsonPropertyName("width")]
        public int Width { get; set; } = 800;

        [JsonPropertyName("height")]
        public int Height { get; set; } = 600;

        [JsonPropertyName("layers")]
        public List<CanvasLayer> Layers { get; set; } = new();

        [JsonPropertyName("activeLayerIndex")]
        public int ActiveLayerIndex { get; set; } = 0;

        [JsonPropertyName("isModified")]
        public bool IsModified { get; set; } = false;

        [JsonIgnore]
        public string DisplayName => IsModified ? FileName + " *" : FileName;
    }

    public class CanvasLayer
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("name")]
        public string Name { get; set; } = "Новый слой";

        [JsonPropertyName("isVisible")]
        public bool IsVisible { get; set; } = true;

        [JsonPropertyName("opacity")]
        public float Opacity { get; set; } = 1.0f;

        [JsonPropertyName("isLocked")]
        public bool IsLocked { get; set; } = false;

        [JsonIgnore]
        public Bitmap? Bitmap { get; set; }

        [JsonIgnore]
        public Graphics? Graphics { get; set; }

        public CanvasLayer Clone()
        {
            return new CanvasLayer
            {
                Id = Guid.NewGuid().ToString(),
                Name = $"{Name} (копия)",
                IsVisible = IsVisible,
                Opacity = Opacity,
                IsLocked = IsLocked
            };
        }
    }

    public class LayerManager
    {
        [JsonPropertyName("layers")]
        public List<CanvasLayer> Layers { get; set; } = new();

        [JsonPropertyName("activeLayerIndex")]
        public int ActiveLayerIndex { get; set; } = 0;

        public CanvasLayer? ActiveLayer => Layers.Count > 0 && ActiveLayerIndex >= 0 && ActiveLayerIndex < Layers.Count
            ? Layers[ActiveLayerIndex]
            : null;
    }

    public class HistoryState
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Description { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public List<LayerSnapshot> LayerSnapshots { get; set; } = new();
    }

    public class LayerSnapshot
    {
        public string LayerId { get; set; } = string.Empty;
        public Bitmap? Bitmap { get; set; }
    }

    public class HistoryManager
    {
        private readonly Stack<HistoryState> _undoStack = new();
        private readonly Stack<HistoryState> _redoStack = new();
        private const int MAX_HISTORY_SIZE = 20;

        public void PushState(GraphicDocument doc, string description)
        {
            var state = new HistoryState { Description = description };

            foreach (var layer in doc.Layers)
            {
                if (layer.Bitmap != null)
                {
                    var snapshot = new LayerSnapshot
                    {
                        LayerId = layer.Id,
                        Bitmap = new Bitmap(layer.Bitmap)
                    };
                    state.LayerSnapshots.Add(snapshot);
                }
            }

            _undoStack.Push(state);
            _redoStack.Clear();

            // Ограничиваем размер истории
            if (_undoStack.Count > MAX_HISTORY_SIZE)
            {
                var oldestState = _undoStack.Last();
                foreach (var snapshot in oldestState.LayerSnapshots)
                {
                    snapshot.Bitmap?.Dispose();
                }
            }
        }

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public HistoryState? Undo(GraphicDocument doc)
        {
            if (!CanUndo) return null;

            var currentState = CreateCurrentState(doc);
            _redoStack.Push(currentState);

            var stateToRestore = _undoStack.Pop();
            RestoreState(doc, stateToRestore);

            return stateToRestore;
        }

        public HistoryState? Redo(GraphicDocument doc)
        {
            if (!CanRedo) return null;

            var currentState = CreateCurrentState(doc);
            _undoStack.Push(currentState);

            var stateToRestore = _redoStack.Pop();
            RestoreState(doc, stateToRestore);

            return stateToRestore;
        }

        private HistoryState CreateCurrentState(GraphicDocument doc)
        {
            var state = new HistoryState { Description = "Текущее состояние" };

            foreach (var layer in doc.Layers)
            {
                if (layer.Bitmap != null)
                {
                    var snapshot = new LayerSnapshot
                    {
                        LayerId = layer.Id,
                        Bitmap = new Bitmap(layer.Bitmap)
                    };
                    state.LayerSnapshots.Add(snapshot);
                }
            }

            return state;
        }

        private void RestoreState(GraphicDocument doc, HistoryState state)
        {
            foreach (var snapshot in state.LayerSnapshots)
            {
                var layer = doc.Layers.FirstOrDefault(l => l.Id == snapshot.LayerId);
                if (layer != null && snapshot.Bitmap != null)
                {
                    layer.Bitmap?.Dispose();
                    layer.Graphics?.Dispose();

                    layer.Bitmap = new Bitmap(snapshot.Bitmap);
                    layer.Graphics = Graphics.FromImage(layer.Bitmap);
                    layer.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                }
            }
        }

        public void Clear()
        {
            foreach (var state in _undoStack)
            {
                foreach (var snapshot in state.LayerSnapshots)
                {
                    snapshot.Bitmap?.Dispose();
                }
            }

            foreach (var state in _redoStack)
            {
                foreach (var snapshot in state.LayerSnapshots)
                {
                    snapshot.Bitmap?.Dispose();
                }
            }

            _undoStack.Clear();
            _redoStack.Clear();
        }
    }

    public class GraphicEditorSession
    {
        [JsonPropertyName("openDocuments")]
        public List<GraphicDocument> OpenDocuments { get; set; } = new();

        [JsonPropertyName("activeDocumentIndex")]
        public int ActiveDocumentIndex { get; set; } = -1;

        [JsonPropertyName("lastSavePath")]
        public string LastSavePath { get; set; } = string.Empty;

        [JsonPropertyName("recentFiles")]
        public List<string> RecentFiles { get; set; } = new();
    }

    public enum DrawingToolType
    {
        Brush,
        Pencil,
        Eraser,
        Fill,
        Text,
        Rectangle,
        Ellipse,
        Line,
        Selection
    }

    public class ToolProperties
    {
        public int BrushSize { get; set; } = 3;
        public Color Color { get; set; } = Color.Black;
        public Color FillColor { get; set; } = Color.Transparent;
        public string FontName { get; set; } = "Arial";
        public int FontSize { get; set; } = 12;
        public bool FillShape { get; set; } = false;
    }
}