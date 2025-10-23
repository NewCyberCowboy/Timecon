using System.Text.Json.Serialization;
using NAudio.Wave;

namespace Timecon.Core.Models
{


    public class MediaFile
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("fileName")]
        public string FileName { get; set; } = string.Empty;

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("artist")]
        public string Artist { get; set; } = string.Empty;

        [JsonPropertyName("album")]
        public string Album { get; set; } = string.Empty;

        [JsonPropertyName("duration")]
        public TimeSpan Duration { get; set; } = TimeSpan.Zero;

        [JsonPropertyName("fileSize")]
        public long FileSize { get; set; } = 0;

        [JsonPropertyName("fileType")]
        public string FileType { get; set; } = string.Empty;

        [JsonPropertyName("lastPlayed")]
        public DateTime LastPlayed { get; set; } = DateTime.MinValue;

        [JsonPropertyName("playCount")]
        public int PlayCount { get; set; } = 0;

        [JsonIgnore]
        public bool IsVideo => FileType.ToLower() is "mp4" or "avi" or "mkv" or "wmv";

        [JsonIgnore]
        public bool IsAudioFile
        {
            get
            {
                var audioExtensions = new[] { ".mp3", ".wav", ".flac", ".aac", ".m4a", ".wma" };
                return audioExtensions.Contains(Path.GetExtension(FilePath).ToLower());
            }
        }

        [JsonIgnore]
        public bool CanPlay => File.Exists(FilePath) && IsAudioFile;

        [JsonIgnore]
        public string DisplayName => string.IsNullOrEmpty(Title) ? FileName : $"{Artist} - {Title}";
    }

    public class Playlist
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [JsonPropertyName("name")]
        public string Name { get; set; } = "Новый плейлист";

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [JsonPropertyName("mediaFiles")]
        public List<MediaFile> MediaFiles { get; set; } = new();

        [JsonPropertyName("isFavorite")]
        public bool IsFavorite { get; set; } = false;

        [JsonIgnore]
        public int TrackCount => MediaFiles.Count;

        [JsonIgnore]
        public TimeSpan TotalDuration => TimeSpan.FromSeconds(MediaFiles.Sum(f => f.Duration.TotalSeconds));
    }

    public class MediaSession
    {
        [JsonPropertyName("currentPlaylist")]
        public Playlist? CurrentPlaylist { get; set; }

        [JsonPropertyName("currentTrackIndex")]
        public int CurrentTrackIndex { get; set; } = -1;

        [JsonPropertyName("currentPosition")]
        public double CurrentPosition { get; set; } = 0;

        [JsonPropertyName("isPlaying")]
        public bool IsPlaying { get; set; } = false;

        [JsonPropertyName("volume")]
        public double Volume { get; set; } = 0.7;

        [JsonPropertyName("lastPlaylist")]
        public string LastPlaylist { get; set; } = string.Empty;

        [JsonPropertyName("recentPlaylists")]
        public List<string> RecentPlaylists { get; set; } = new();

        [JsonPropertyName("playHistory")]
        public List<PlayHistoryItem> PlayHistory { get; set; } = new();

        [JsonIgnore]
        public MediaFile? CurrentTrack =>
            CurrentPlaylist != null &&
            CurrentTrackIndex >= 0 &&
            CurrentTrackIndex < CurrentPlaylist.MediaFiles.Count
                ? CurrentPlaylist.MediaFiles[CurrentTrackIndex]
                : null;
    }

    public class PlayHistoryItem
    {
        public string TrackId { get; set; } = string.Empty;
        public DateTime PlayedAt { get; set; } = DateTime.Now;
        public TimeSpan Duration { get; set; } = TimeSpan.Zero;
    }

    public enum RepeatMode
    {
        None,
        RepeatAll,
        RepeatOne
    }

    public enum PlayerState
    {
        Stopped,
        Playing,
        Paused
    }

    // Класс для управления состоянием плеера
    public class AudioPlayerState
    {
        public WaveOutEvent? WaveOut { get; set; }
        public AudioFileReader? AudioFile { get; set; }
        public MediaFile? CurrentMedia { get; set; }
        public bool IsPlaying { get; set; } = false;
        public float Volume { get; set; } = 0.7f;
        public TimeSpan CurrentTime => AudioFile?.CurrentTime ?? TimeSpan.Zero;
        public TimeSpan TotalTime => AudioFile?.TotalTime ?? TimeSpan.Zero;
    }
}