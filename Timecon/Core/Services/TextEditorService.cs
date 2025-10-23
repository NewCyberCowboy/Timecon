using System.Text;
using System.Text.Json;
using Timecon.Core.Models;

namespace Timecon.Core.Services
{
    public class TextEditorService
    {
        private readonly string _sessionPath;
        private TextEditorSession _session;

        public TextEditorService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appDataPath, "Timecon");
            Directory.CreateDirectory(appFolder);
            _sessionPath = Path.Combine(appFolder, "text_editor_session.json");

            LoadSession();
        }

        public TextEditorSession GetSession() => _session;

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
                    _session = JsonSerializer.Deserialize<TextEditorSession>(json) ?? new TextEditorSession();
                }
                else
                {
                    _session = new TextEditorSession();
                    SaveSession();
                }
            }
            catch (Exception)
            {
                _session = new TextEditorSession();
            }
        }

        public TextDocument CreateNewDocument()
        {
            var doc = new TextDocument
            {
                FileName = $"Новый документ {_session.OpenDocuments.Count + 1}",
                Content = "",
                Language = "text"
            };

            _session.OpenDocuments.Add(doc);
            _session.ActiveDocumentIndex = _session.OpenDocuments.Count - 1;
            SaveSession();

            return doc;
        }

        public async Task<TextDocument?> OpenFileAsync(string filePath)
        {
            try
            {
                var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
                var doc = new TextDocument
                {
                    FilePath = filePath,
                    FileName = Path.GetFileName(filePath),
                    Content = content,
                    Language = DetectLanguage(filePath)
                };

                _session.OpenDocuments.Add(doc);
                _session.ActiveDocumentIndex = _session.OpenDocuments.Count - 1;
                SaveSession();

                return doc;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async Task<bool> SaveFileAsync(TextDocument document)
        {
            try
            {
                if (string.IsNullOrEmpty(document.FilePath))
                {
                    return await SaveFileAsAsync(document);
                }

                await File.WriteAllTextAsync(document.FilePath, document.Content, Encoding.UTF8);
                document.IsModified = false;
                SaveSession();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> SaveFileAsAsync(TextDocument document)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Сохранить файл"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                document.FilePath = saveDialog.FileName;
                document.FileName = Path.GetFileName(saveDialog.FileName);
                document.Language = DetectLanguage(saveDialog.FileName);
                return await SaveFileAsync(document);
            }

            return false;
        }

        private string DetectLanguage(string filePath)
        {
            var extension = Path.GetExtension(filePath).ToLower();
            return extension switch
            {
                ".cs" => "csharp",
                ".html" => "html",
                ".css" => "css",
                ".js" => "javascript",
                ".json" => "json",
                ".xml" => "xml",
                _ => "text"
            };
        }
    }
}