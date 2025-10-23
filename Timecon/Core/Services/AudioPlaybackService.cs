using System.Timers;
using NAudio.Wave;
using Timecon.Core.Models;

namespace Timecon.Core.Services
{
    public class AudioPlaybackService : IDisposable
    {
        private AudioPlayerState _playerState;
        private System.Timers.Timer? _progressTimer;

        public event Action<TimeSpan, TimeSpan>? PlaybackProgress;
        public event Action? PlaybackStarted;
        public event Action? PlaybackStopped;
        public event Action? PlaybackPaused;

        public AudioPlaybackService()
        {
            _playerState = new AudioPlayerState();
        }

        public bool LoadFile(string filePath)
        {
            try
            {
                Stop();

                if (!File.Exists(filePath))
                    return false;

                // Создаем AudioFileReader для чтения аудиофайла
                _playerState.AudioFile = new AudioFileReader(filePath);
                _playerState.WaveOut = new WaveOutEvent();
                _playerState.WaveOut.Init(_playerState.AudioFile);
                _playerState.WaveOut.Volume = _playerState.Volume;

                // Подписываемся на события
                _playerState.WaveOut.PlaybackStopped += OnPlaybackStopped;

                // Запускаем таймер для обновления прогресса
                _progressTimer = new System.Timers.Timer(100);
                _progressTimer.Elapsed += (s, e) => UpdateProgress();
                _progressTimer.Start();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void Play()
        {
            if (_playerState.WaveOut != null && _playerState.AudioFile != null)
            {
                _playerState.WaveOut.Play();
                _playerState.IsPlaying = true;
                PlaybackStarted?.Invoke();
            }
        }

        public void Pause()
        {
            if (_playerState.WaveOut != null)
            {
                _playerState.WaveOut.Pause();
                _playerState.IsPlaying = false;
                PlaybackPaused?.Invoke();
            }
        }

        public void Stop()
        {
            _progressTimer?.Stop();
            _progressTimer?.Dispose();
            _progressTimer = null;

            if (_playerState.WaveOut != null)
            {
                _playerState.WaveOut.Stop();
                _playerState.IsPlaying = false;
            }

            _playerState.AudioFile?.Dispose();
            _playerState.AudioFile = null;
            _playerState.WaveOut?.Dispose();
            _playerState.WaveOut = null;

            PlaybackStopped?.Invoke();
        }

        public void SetVolume(float volume)
        {
            _playerState.Volume = Math.Clamp(volume, 0.0f, 1.0f);
            if (_playerState.WaveOut != null)
            {
                _playerState.WaveOut.Volume = _playerState.Volume;
            }
        }

        public float GetVolume() => _playerState.Volume;

        public void Seek(TimeSpan position)
        {
            if (_playerState.AudioFile != null)
            {
                _playerState.AudioFile.CurrentTime = position;
            }
        }

        public TimeSpan GetCurrentTime() => _playerState.CurrentTime;
        public TimeSpan GetTotalTime() => _playerState.TotalTime;
        public bool IsPlaying => _playerState.IsPlaying;

        private void UpdateProgress()
        {
            if (_playerState.IsPlaying && _playerState.AudioFile != null)
            {
                PlaybackProgress?.Invoke(_playerState.CurrentTime, _playerState.TotalTime);
            }
        }

        private void OnPlaybackStopped(object? sender, StoppedEventArgs e)
        {
            _playerState.IsPlaying = false;
            PlaybackStopped?.Invoke();
        }

        public void Dispose()
        {
            Stop();
            _progressTimer?.Dispose();
        }
    }
}