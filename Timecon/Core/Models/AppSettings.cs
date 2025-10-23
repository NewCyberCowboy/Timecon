using System.Text.Json.Serialization;

namespace Timecon.Core.Models
{
    public class AppSettings
    {
        [JsonPropertyName("windowState")]
        public WindowStateSettings WindowState { get; set; } = new WindowStateSettings();

        [JsonPropertyName("mediaPlayer")]
        public MediaPlayerSettings MediaPlayer { get; set; } = new MediaPlayerSettings();

        [JsonPropertyName("textEditor")]
        public TextEditorSettings TextEditor { get; set; } = new TextEditorSettings(); 

        [JsonPropertyName("graphicEditor")]
        public GraphicEditorSettings GraphicEditor { get; set; } = new GraphicEditorSettings();

        [JsonPropertyName("organizer")]
        public OrganizerSettings Organizer { get; set; } = new OrganizerSettings();
    }

    public class WindowStateSettings
    {
        [JsonPropertyName("width")]
        public int Width { get; set; } = 1200;

        [JsonPropertyName("height")]
        public int Height { get; set; } = 800;

        [JsonPropertyName("isMaximized")]
        public bool IsMaximized { get; set; } = false;

        [JsonPropertyName("lastModule")]
        public string LastModule { get; set; } = "organizer";
    }

    public class MediaPlayerSettings
    {
        [JsonPropertyName("volume")]
        public double Volume { get; set; } = 0.7;

        [JsonPropertyName("isMuted")]
        public bool IsMuted { get; set; } = false;

        [JsonPropertyName("repeatMode")]
        public RepeatMode RepeatMode { get; set; } = RepeatMode.None;

        [JsonPropertyName("shuffle")]
        public bool Shuffle { get; set; } = false;

        [JsonPropertyName("lastPlaylist")]
        public string LastPlaylist { get; set; } = string.Empty;

        [JsonPropertyName("lastPosition")]
        public double LastPosition { get; set; } = 0;

        [JsonPropertyName("theme")]
        public string Theme { get; set; } = "dark";
    }

    public class TextEditorSettings
    {
        [JsonPropertyName("fontFamily")]
        public string FontFamily { get; set; } = "Consolas";

        [JsonPropertyName("fontSize")]
        public int FontSize { get; set; } = 11;

        [JsonPropertyName("wordWrap")]
        public bool WordWrap { get; set; } = false;

        [JsonPropertyName("showLineNumbers")]
        public bool ShowLineNumbers { get; set; } = true;

        [JsonPropertyName("autoSave")]
        public bool AutoSave { get; set; } = true;

        [JsonPropertyName("tabSize")]
        public int TabSize { get; set; } = 4;

        [JsonPropertyName("encoding")]
        public string Encoding { get; set; } = "UTF-8";

        [JsonPropertyName("recentFiles")]
        public List<string> RecentFiles { get; set; } = new();

        [JsonPropertyName("syntaxHighlighting")]
        public bool SyntaxHighlighting { get; set; } = true;
    }

    public class GraphicEditorSettings
    {
        [JsonPropertyName("defaultBrushSize")]
        public int DefaultBrushSize { get; set; } = 3;

        [JsonPropertyName("defaultTool")]
        public string DefaultTool { get; set; } = "Brush";

        [JsonPropertyName("canvasWidth")]
        public int CanvasWidth { get; set; } = 800;

        [JsonPropertyName("canvasHeight")]
        public int CanvasHeight { get; set; } = 600;

        [JsonPropertyName("backgroundColor")]
        public string BackgroundColor { get; set; } = "#FFFFFF";

        [JsonPropertyName("recentFiles")]
        public List<string> RecentFiles { get; set; } = new();
    }

    public class OrganizerSettings
    {
        [JsonPropertyName("viewMode")]
        public string ViewMode { get; set; } = "Combined";
    }
}