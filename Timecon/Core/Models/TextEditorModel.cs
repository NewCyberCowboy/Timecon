using System.Text.Json.Serialization;

namespace Timecon.Core.Models
{
    public class TextEditorSession
    {
        [JsonPropertyName("openDocuments")]
        public List<TextDocument> OpenDocuments { get; set; } = new();

        [JsonPropertyName("activeDocumentIndex")]
        public int ActiveDocumentIndex { get; set; } = -1;

        [JsonPropertyName("lastSavePath")]
        public string LastSavePath { get; set; } = string.Empty;
    }


    public class TextDocument
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = "Новый документ";

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("isModified")]
        public bool IsModified { get; set; } = false;

        [JsonPropertyName("language")]
        public string Language { get; set; } = "text";

        [JsonPropertyName("encoding")]
        public string Encoding { get; set; } = "UTF-8";

        [JsonIgnore]
        public string DisplayName => IsModified ? FileName + " *" : FileName;
    }

}