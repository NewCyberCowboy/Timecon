using NAudio.Wave;
using System.Text.Json;
using Timecon.Core.Models;

namespace Timecon.Core.Services
{
    public class MediaPlayerService : IDisposable
    {
        private readonly string _sessionPath;
        private readonly string _playlistsPath;
        private MediaSession _session;
        private AudioPlaybackService _audioPlayback;
        private List<Playlist> _playlists;

        public MediaPlayerService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appDataPath, "Timecon");
            Directory.CreateDirectory(appFolder);

            _sessionPath = Path.Combine(appFolder, "media_player_session.json");
            _playlistsPath = Path.Combine(appFolder, "media_player_playlists.json");
            _audioPlayback = new AudioPlaybackService();

            LoadSession();
            _playlists = LoadPlaylists();

            // Восстанавливаем последний плейлист
            if (!string.IsNullOrEmpty(_session.LastPlaylist))
            {
                var lastPlaylist = _playlists.FirstOrDefault(p => p.Id == _session.LastPlaylist);
                if (lastPlaylist != null)
                {
                    _session.CurrentPlaylist = lastPlaylist;
                }
            }
        }

        public MediaSession GetSession() => _session;
        public AudioPlaybackService GetAudioPlayback() => _audioPlayback;

        public void SaveSession()
        {
            try
            {
                // Сохраняем текущую позицию
                if (_session.CurrentTrack != null)
                {
                    _session.CurrentPosition = _audioPlayback.GetCurrentTime().TotalSeconds;
                }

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
                    _session = JsonSerializer.Deserialize<MediaSession>(json) ?? new MediaSession();
                }
                else
                {
                    _session = new MediaSession();
                    SaveSession();
                }
            }
            catch (Exception)
            {
                _session = new MediaSession();
            }
        }

        public List<Playlist> LoadPlaylists()
        {
            try
            {
                if (File.Exists(_playlistsPath))
                {
                    string json = File.ReadAllText(_playlistsPath);
                    return JsonSerializer.Deserialize<List<Playlist>>(json) ?? new List<Playlist>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки плейлистов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return new List<Playlist>();
        }

        public void SavePlaylists()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_playlists, options);
                File.WriteAllText(_playlistsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения плейлистов: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public MediaFile? CreateMediaFile(string filePath)
        {
            try
            {
                var fileInfo = new FileInfo(filePath);

                // Пробуем получить длительность через NAudio
                TimeSpan duration = TimeSpan.Zero;
                try
                {
                    using var audioFile = new AudioFileReader(filePath);
                    duration = audioFile.TotalTime;
                }
                catch
                {
                    // Если не аудиофайл, оставляем длительность 0
                }

                var mediaFile = new MediaFile
                {
                    FilePath = filePath,
                    FileName = Path.GetFileName(filePath),
                    FileType = Path.GetExtension(filePath).ToLower().TrimStart('.'),
                    FileSize = fileInfo.Length,
                    Duration = duration,
                    Title = Path.GetFileNameWithoutExtension(filePath)
                };

                return mediaFile;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания медиафайла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public Playlist CreatePlaylist(string name)
        {
            return new Playlist { Name = name };
        }

        public void AddToPlaylist(Playlist playlist, MediaFile mediaFile)
        {
            playlist.MediaFiles.Add(mediaFile);
            SavePlaylists();
        }

        public void RemoveFromPlaylist(Playlist playlist, int index)
        {
            if (index >= 0 && index < playlist.MediaFiles.Count)
            {
                playlist.MediaFiles.RemoveAt(index);
                SavePlaylists();
            }
        }

        public bool PlayTrack(MediaFile track)
        {
            if (track?.CanPlay != true) return false;

            try
            {
                if (_audioPlayback.LoadFile(track.FilePath))
                {
                    // Восстанавливаем позицию если это тот же трек
                    if (_session.CurrentTrack?.Id == track.Id)
                    {
                        _audioPlayback.Seek(TimeSpan.FromSeconds(_session.CurrentPosition));
                    }

                    _audioPlayback.Play();

                    // Обновляем сессию
                    _session.CurrentTrackIndex = _session.CurrentPlaylist?.MediaFiles
                        .FindIndex(f => f.Id == track.Id) ?? -1;

                    // Добавляем в историю
                    _session.PlayHistory.Add(new PlayHistoryItem
                    {
                        TrackId = track.Id,
                        PlayedAt = DateTime.Now,
                        Duration = track.Duration
                    });

                    track.PlayCount++;
                    track.LastPlayed = DateTime.Now;

                    SaveSession();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка воспроизведения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        public void PlayNext()
        {
            if (_session.CurrentPlaylist == null || _session.CurrentTrackIndex == -1) return;

            var nextIndex = (_session.CurrentTrackIndex + 1) % _session.CurrentPlaylist.MediaFiles.Count;
            var nextTrack = _session.CurrentPlaylist.MediaFiles[nextIndex];

            PlayTrack(nextTrack);
        }

        public void PlayPrevious()
        {
            if (_session.CurrentPlaylist == null || _session.CurrentTrackIndex == -1) return;

            var prevIndex = _session.CurrentTrackIndex - 1;
            if (prevIndex < 0) prevIndex = _session.CurrentPlaylist.MediaFiles.Count - 1;

            var prevTrack = _session.CurrentPlaylist.MediaFiles[prevIndex];
            PlayTrack(prevTrack);
        }

        public void Dispose()
        {
            _audioPlayback?.Dispose();
        }
    }
}