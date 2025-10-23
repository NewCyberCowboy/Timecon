using System.ComponentModel;
using System.Drawing.Drawing2D;
using Timecon.Core.Models;
using Timecon.Core.Services;

namespace Timecon.Modules.MediaPlayer
{
    public partial class MediaPlayerControl : UserControl
    {
        private readonly SettingsService _settingsService;
        private readonly MediaPlayerService _mediaPlayerService;
        private readonly AudioPlaybackService _audioPlayback;
        private MediaSession _session;
        private List<Playlist> _playlists;

        // Цветовая схема
        private readonly Color _backgroundColor = Color.FromArgb(30, 30, 30);
        private readonly Color _panelColor = Color.FromArgb(45, 45, 48);
        private readonly Color _accentColor = Color.FromArgb(0, 122, 204);
        private readonly Color _textColor = Color.White;
        private readonly Color _secondaryTextColor = Color.FromArgb(136, 136, 136);

        // Элементы интерфейса
        private Panel navigationPanel;
        private Panel playlistsPanel;
        private Panel mainContentPanel;
        private Panel controlPanel;
        private Button backButton;

        // Управление
        private Button playButton, pauseButton, stopButton;
        private Button nextButton, prevButton;
        private TrackBar volumeTrackBar;
        private TrackBar progressTrackBar;
        private Label timeLabel;
        private Label trackInfoLabel;
        private ListBox playlistsListBox;
        private ListBox tracksListBox;

        // Таймер для обновления UI
        private System.Windows.Forms.Timer _uiTimer;

        public MediaPlayerControl(SettingsService settingsService)
        {
            _settingsService = settingsService;
            _mediaPlayerService = new MediaPlayerService();
            _audioPlayback = _mediaPlayerService.GetAudioPlayback();
            _session = _mediaPlayerService.GetSession();
            _playlists = _mediaPlayerService.LoadPlaylists();

            InitializeComponent();
            SetupAudioEvents();
            ApplyDarkTheme();
            LoadInitialData();
            StartUITimer();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(1000, 700);
            this.BackColor = _backgroundColor;
            this.Font = new Font("Segoe UI", 9);

            CreateNavigationPanel();
            CreatePlaylistsPanel();
            CreateMainContentPanel();
            CreateControlPanel();

            this.ResumeLayout(false);
        }

        private void SetupAudioEvents()
        {
            _audioPlayback.PlaybackProgress += OnPlaybackProgress;
            _audioPlayback.PlaybackStarted += OnPlaybackStarted;
            _audioPlayback.PlaybackStopped += OnPlaybackStopped;
            _audioPlayback.PlaybackPaused += OnPlaybackPaused;
        }

        private void CreateNavigationPanel()
        {
            navigationPanel = new Panel
            {
                Width = 200,
                Dock = DockStyle.Right,
                BackColor = _panelColor,
                Padding = new Padding(10)
            };

            var navLabel = new Label
            {
                Text = "Навигация",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = _textColor,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            backButton = new RoundedButton
            {
                Text = "🏠 На главную",
                Size = new Size(180, 40),
                Location = new Point(10, 50),
                BackColor = _accentColor,
                ForeColor = _textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                CornerRadius = 20
            };
            backButton.FlatAppearance.BorderSize = 0;
            backButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 153, 255);
            backButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 158);
            backButton.Click += (s, e) => ReturnToLauncher();

            var separator = new Label
            {
                Text = "Быстрый доступ:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = _secondaryTextColor,
                AutoSize = true,
                Location = new Point(10, 110)
            };

            var organizerBtn = CreateNavButton("🗓️ Органайзер", 140);
            var textEditorBtn = CreateNavButton("📝 Текстовый редактор", 185);
            var graphicEditorBtn = CreateNavButton("🎨 Графический редактор", 230);

            organizerBtn.Click += (s, e) => SwitchToModule("organizer");
            textEditorBtn.Click += (s, e) => SwitchToModule("textEditor");
            graphicEditorBtn.Click += (s, e) => SwitchToModule("graphicEditor");

            // Статус воспроизведения
            var statusLabel = new Label
            {
                Text = "Статус: Остановлено",
                Font = new Font("Segoe UI", 9),
                ForeColor = _secondaryTextColor,
                AutoSize = true,
                Location = new Point(10, 300)
            };

            // Кнопка добавления файлов
            var addFilesBtn = new RoundedButton
            {
                Text = "📁 Добавить файлы",
                Size = new Size(180, 35),
                Location = new Point(10, 350),
                BackColor = _accentColor,
                ForeColor = _textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            addFilesBtn.Click += (s, e) => AddMediaFiles();

            navigationPanel.Controls.AddRange(new Control[] {
                navLabel, backButton, separator,
                organizerBtn, textEditorBtn, graphicEditorBtn,
                statusLabel, addFilesBtn
            });

            this.Controls.Add(navigationPanel);
        }

        private RoundedButton CreateNavButton(string text, int top)
        {
            return new RoundedButton
            {
                Text = text,
                Size = new Size(180, 35),
                Location = new Point(10, top),
                BackColor = Color.Transparent,
                ForeColor = _textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
        }

        private void CreatePlaylistsPanel()
        {
            playlistsPanel = new Panel
            {
                Width = 250,
                Dock = DockStyle.Left,
                BackColor = _panelColor,
                Padding = new Padding(10)
            };

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            var playlistsLabel = new Label
            {
                Text = "🎵 Плейлисты",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = _textColor,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var addPlaylistBtn = new Button
            {
                Text = "+",
                Size = new Size(30, 30),
                Dock = DockStyle.Right,
                BackColor = _accentColor,
                ForeColor = _textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            addPlaylistBtn.FlatAppearance.BorderSize = 0;
            addPlaylistBtn.Click += (s, e) => AddNewPlaylist();

            headerPanel.Controls.AddRange(new Control[] { playlistsLabel, addPlaylistBtn });

            // Список плейлистов
            playlistsListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = _backgroundColor,
                ForeColor = _textColor,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10)
            };
            playlistsListBox.SelectedIndexChanged += (s, e) => LoadPlaylistTracks();

            playlistsPanel.Controls.Add(playlistsListBox);
            playlistsPanel.Controls.Add(headerPanel);

            this.Controls.Add(playlistsPanel);
        }

        private void CreateMainContentPanel()
        {
            mainContentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = _backgroundColor,
                Padding = new Padding(250, 0, 200, 60)
            };

            // Список треков текущего плейлиста
            tracksListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = _backgroundColor,
                ForeColor = _textColor,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 10)
            };
            tracksListBox.DoubleClick += (s, e) => PlaySelectedTrack();

            mainContentPanel.Controls.Add(tracksListBox);
            this.Controls.Add(mainContentPanel);
        }

        private void CreateControlPanel()
        {
            controlPanel = new Panel
            {
                Height = 80,
                Dock = DockStyle.Bottom,
                BackColor = _panelColor,
                Padding = new Padding(20, 10, 20, 10)
            };

            // Кнопки управления
            prevButton = CreateControlButton("⏮", 20);
            playButton = CreateControlButton("▶", 70);
            pauseButton = CreateControlButton("⏸", 120);
            stopButton = CreateControlButton("⏹", 170);
            nextButton = CreateControlButton("⏭", 220);

            playButton.Click += (s, e) => Play();
            pauseButton.Click += (s, e) => Pause();
            stopButton.Click += (s, e) => Stop();
            prevButton.Click += (s, e) => PreviousTrack();
            nextButton.Click += (s, e) => NextTrack();

            // Прогресс-бар
            progressTrackBar = new TrackBar
            {
                Location = new Point(270, 15),
                Size = new Size(400, 20),
                Minimum = 0,
                Maximum = 100,
                Value = 0
            };
            progressTrackBar.Scroll += (s, e) => SeekToPosition(progressTrackBar.Value);

            // Время
            timeLabel = new Label
            {
                Text = "00:00 / 00:00",
                Location = new Point(680, 17),
                Size = new Size(120, 20),
                ForeColor = _textColor,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Информация о треке
            trackInfoLabel = new Label
            {
                Text = "Трек не выбран",
                Location = new Point(270, 40),
                Size = new Size(400, 20),
                ForeColor = _textColor,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            // Регулятор громкости
            var volumeLabel = new Label
            {
                Text = "🔊",
                Location = new Point(820, 17),
                Size = new Size(30, 20),
                ForeColor = _textColor,
                TextAlign = ContentAlignment.MiddleCenter
            };

            volumeTrackBar = new TrackBar
            {
                Location = new Point(850, 15),
                Size = new Size(120, 20),
                Minimum = 0,
                Maximum = 100,
                Value = 70
            };
            volumeTrackBar.Scroll += (s, e) => SetVolume(volumeTrackBar.Value);

            controlPanel.Controls.AddRange(new Control[] {
                prevButton, playButton, pauseButton, stopButton, nextButton,
                progressTrackBar, timeLabel, trackInfoLabel,
                volumeLabel, volumeTrackBar
            });

            this.Controls.Add(controlPanel);
        }

        private Button CreateControlButton(string text, int left)
        {
            return new RoundedButton
            {
                Text = text,
                Size = new Size(40, 40),
                Location = new Point(left, 20),
                BackColor = _accentColor,
                ForeColor = _textColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                CornerRadius = 20
            };
        }

        // РЕАЛЬНЫЕ МЕТОДЫ ВОСПРОИЗВЕДЕНИЯ

        private void Play()
        {
            if (_session.CurrentTrack != null)
            {
                _audioPlayback.Play();
            }
            else if (tracksListBox.SelectedItem != null)
            {
                PlaySelectedTrack();
            }
        }

        private void Pause() => _audioPlayback.Pause();
        private void Stop() => _audioPlayback.Stop();

        private void PreviousTrack() => _mediaPlayerService.PlayPrevious();
        private void NextTrack() => _mediaPlayerService.PlayNext();

        private void SetVolume(int volume)
        {
            float volumeNormalized = volume / 100.0f;
            _audioPlayback.SetVolume(volumeNormalized);
        }

        private void SeekToPosition(int positionPercent)
        {
            var totalTime = _audioPlayback.GetTotalTime();
            if (totalTime > TimeSpan.Zero)
            {
                var newPosition = TimeSpan.FromTicks(totalTime.Ticks * positionPercent / 100);
                _audioPlayback.Seek(newPosition);
            }
        }

        private void PlaySelectedTrack()
        {
            if (tracksListBox.SelectedItem is MediaFile track)
            {
                _mediaPlayerService.PlayTrack(track);
                UpdateTrackInfo(track);
            }
        }

        // ОБРАБОТЧИКИ СОБЫТИЙ АУДИО

        private void OnPlaybackProgress(TimeSpan current, TimeSpan total)
        {
            if (progressTrackBar.InvokeRequired)
            {
                progressTrackBar.Invoke(new Action(() => OnPlaybackProgress(current, total)));
                return;
            }

            if (total > TimeSpan.Zero)
            {
                int progress = (int)(current.TotalSeconds / total.TotalSeconds * 100);
                progressTrackBar.Value = Math.Min(progress, progressTrackBar.Maximum);

                timeLabel.Text = $"{current:mm\\:ss} / {total:mm\\:ss}";
            }
        }

        private void OnPlaybackStarted()
        {
            UpdatePlayerStatus("Воспроизведение");
            UpdateControlButtons(true);
        }

        private void OnPlaybackPaused()
        {
            UpdatePlayerStatus("Пауза");
            UpdateControlButtons(false);
        }

        private void OnPlaybackStopped()
        {
            UpdatePlayerStatus("Остановлено");
            UpdateControlButtons(false);

            // Сбрасываем прогресс
            progressTrackBar.Value = 0;
            timeLabel.Text = "00:00 / 00:00";
        }

        // UI МЕТОДЫ

        private void UpdateControlButtons(bool isPlaying)
        {
            playButton.Enabled = !isPlaying;
            pauseButton.Enabled = isPlaying;
        }

        private void UpdatePlayerStatus(string status)
        {
            foreach (Control control in navigationPanel.Controls)
            {
                if (control is Label label && label.Text.StartsWith("Статус:"))
                {
                    label.Text = $"Статус: {status}";
                    break;
                }
            }
        }

        private void UpdateTrackInfo(MediaFile track)
        {
            trackInfoLabel.Text = $"{track.Artist} - {track.Title}";
            if (string.IsNullOrEmpty(track.Artist))
            {
                trackInfoLabel.Text = track.Title;
            }
        }

        private void LoadPlaylistTracks()
        {
            if (playlistsListBox.SelectedItem is Playlist playlist)
            {
                _session.CurrentPlaylist = playlist;
                tracksListBox.Items.Clear();

                foreach (var track in playlist.MediaFiles)
                {
                    tracksListBox.Items.Add(track);
                }

                // Сохраняем выбор плейлиста
                _session.LastPlaylist = playlist.Id;
                _mediaPlayerService.SaveSession();
            }
        }

        private void AddMediaFiles()
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "Аудио файлы (*.mp3;*.wav;*.flac;*.m4a;*.aac)|*.mp3;*.wav;*.flac;*.m4a;*.aac|Все файлы (*.*)|*.*",
                Title = "Добавить медиафайлы",
                Multiselect = true
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                var currentPlaylist = _session.CurrentPlaylist ?? _playlists.First();

                foreach (var filePath in openDialog.FileNames)
                {
                    var mediaFile = _mediaPlayerService.CreateMediaFile(filePath);
                    if (mediaFile != null)
                    {
                        _mediaPlayerService.AddToPlaylist(currentPlaylist, mediaFile);
                    }
                }

                LoadPlaylistTracks();
            }
        }

        private void AddNewPlaylist()
        {
            using var dialog = new Form
            {
                Text = "Новый плейлист",
                Size = new Size(300, 150),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = _backgroundColor,
                ForeColor = _textColor
            };

            var nameLabel = new Label { Text = "Название:", Location = new Point(10, 20), AutoSize = true, ForeColor = _textColor };
            var nameTextBox = new TextBox { Location = new Point(80, 20), Size = new Size(200, 20), BackColor = _panelColor, ForeColor = _textColor };

            var saveButton = new Button { Text = "Создать", Location = new Point(80, 60), Size = new Size(80, 25), BackColor = _accentColor, ForeColor = _textColor };
            var cancelButton = new Button { Text = "Отмена", Location = new Point(170, 60), Size = new Size(80, 25), BackColor = _panelColor, ForeColor = _textColor };

            saveButton.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    var newPlaylist = _mediaPlayerService.CreatePlaylist(nameTextBox.Text);
                    _playlists.Add(newPlaylist);
                    _mediaPlayerService.SavePlaylists();
                    RefreshPlaylistsList();
                    dialog.Close();
                }
            };

            cancelButton.Click += (s, e) => dialog.Close();

            dialog.Controls.AddRange(new Control[] { nameLabel, nameTextBox, saveButton, cancelButton });
            dialog.ShowDialog();
        }

        private void RefreshPlaylistsList()
        {
            playlistsListBox.Items.Clear();
            foreach (var playlist in _playlists)
            {
                playlistsListBox.Items.Add(playlist);
            }
        }

        private void LoadInitialData()
        {
            RefreshPlaylistsList();

            // Выбираем первый плейлист
            if (playlistsListBox.Items.Count > 0)
            {
                playlistsListBox.SelectedIndex = 0;
            }

            // Восстанавливаем громкость
            volumeTrackBar.Value = (int)(_audioPlayback.GetVolume() * 100);
        }

        private void StartUITimer()
        {
            _uiTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _uiTimer.Tick += (s, e) => UpdateUI();
            _uiTimer.Start();
        }

        private void UpdateUI()
        {
            // Обновляем прогресс, если пользователь не перематывает
            if (!progressTrackBar.Focused && _audioPlayback.IsPlaying)
            {
                var current = _audioPlayback.GetCurrentTime();
                var total = _audioPlayback.GetTotalTime();

                if (total > TimeSpan.Zero)
                {
                    int progress = (int)(current.TotalSeconds / total.TotalSeconds * 100);
                    progressTrackBar.Value = Math.Min(progress, progressTrackBar.Maximum);
                    timeLabel.Text = $"{current:mm\\:ss} / {total:mm\\:ss}";
                }
            }
        }

        private void ApplyDarkTheme()
        {
            // Применяем темную тему ко всем элементам
            foreach (Control control in this.Controls)
            {
                ApplyDarkThemeToControl(control);
            }
        }

        private void ApplyDarkThemeToControl(Control control)
        {
            if (control is Button button)
            {
                if (button.BackColor != _accentColor)
                {
                    button.BackColor = _panelColor;
                    button.ForeColor = _textColor;
                }
            }
            else if (control is ListBox listBox)
            {
                listBox.BackColor = _backgroundColor;
                listBox.ForeColor = _textColor;
            }
            else if (control is TrackBar trackBar)
            {
                // TrackBar требует дополнительной настройки для темной темы
            }

            foreach (Control childControl in control.Controls)
            {
                ApplyDarkThemeToControl(childControl);
            }
        }

        private void ReturnToLauncher()
        {
            var mainForm = this.FindForm() as MainForm;
            mainForm?.ShowLauncherScreen();
        }

        private void ShowMessage(string moduleName)
        {
            MessageBox.Show($"Переход к модулю: {moduleName}", "Быстрый доступ",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SwitchToModule(string moduleKey)
        {
            var mainForm = this.FindForm() as MainForm;
            if (mainForm != null)
            {
                // ИСПРАВЛЕНИЕ: используем Public вместо NonPublic
                var switchMethod = typeof(MainForm).GetMethod("SwitchToModule",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

                if (switchMethod != null)
                {
                    switchMethod.Invoke(mainForm, new object[] { moduleKey });
                }
                else
                {
                    // Fallback: прямой вызов если рефлексия не работает
                    mainForm.SwitchToModule(moduleKey);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _uiTimer?.Stop();
                _uiTimer?.Dispose();
                _mediaPlayerService?.Dispose();
            }
            base.Dispose(disposing);
        }

        // Класс для кнопок с закругленными углами
        private class RoundedButton : Button
        {
            private int _cornerRadius = 15;

            [DefaultValue(15)]
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
            public int CornerRadius
            {
                get => _cornerRadius;
                set
                {
                    if (value != _cornerRadius)
                    {
                        _cornerRadius = value;
                        Invalidate();
                    }
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                var path = new GraphicsPath();
                path.AddLine(CornerRadius, 0, Width - CornerRadius, 0);
                path.AddArc(Width - CornerRadius, 0, CornerRadius, CornerRadius, 270, 90);
                path.AddLine(Width, CornerRadius, Width, Height - CornerRadius);
                path.AddArc(Width - CornerRadius, Height - CornerRadius, CornerRadius, CornerRadius, 0, 90);
                path.AddLine(Width - CornerRadius, Height, CornerRadius, Height);
                path.AddArc(0, Height - CornerRadius, CornerRadius, CornerRadius, 90, 90);
                path.AddLine(0, Height - CornerRadius, 0, CornerRadius);
                path.AddArc(0, 0, CornerRadius, CornerRadius, 180, 90);

                this.Region = new Region(path);
            }
        }
    }
}