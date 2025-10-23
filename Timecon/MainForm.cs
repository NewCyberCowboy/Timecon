using System.Windows.Forms;
using Timecon.Core.Interfaces;
using Timecon.Core.Services;
using Timecon.Modules.GraphicEditor;
using Timecon.Modules.MediaPlayer;
using Timecon.Modules.Organizer;
using Timecon.Modules.TextEditor;

namespace Timecon
{
    public partial class MainForm : Form
    {
        private readonly SettingsService _settingsService;
        private readonly Dictionary<string, IModule> _modules;
        private IModule _currentModule;

        public MainForm()
        {
            InitializeComponent();
            _settingsService = new SettingsService();
            _modules = new Dictionary<string, IModule>();

            InitializeModules();
            ShowLauncherScreen(); // Показываем лаунчер вместо модуля
            ApplySettings();
            SetupEventHandlers();
        }

        private void InitializeModules()
        {
            // Регистрация модулей
            RegisterModule("organizer", new OrganizerModule(_settingsService));
            RegisterModule("textEditor", new TextEditorModule(_settingsService));
            RegisterModule("mediaPlayer", new MediaPlayerModule(_settingsService));
            RegisterModule("graphicEditor", new GraphicEditorModule(_settingsService));
        }

        // ПОКАЗЫВАЕМ ЭКРАН ЛАУНЧЕРА
        public void ShowLauncherScreen()
        {
            // Полностью очищаем contentPanel
            contentPanel.Controls.Clear();

            // Сбрасываем текущий модуль
            _currentModule = null;

            var launcherPanel = new Panel();
            launcherPanel.Dock = DockStyle.Fill;
            launcherPanel.BackColor = Color.White;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Timecon",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Подзаголовок
            var subtitleLabel = new Label
            {
                Text = "Интегрированный пакет приложений",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Панель для кнопок приложений
            var appsPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            // Создаем кнопки для каждого модуля
            foreach (var moduleKey in _modules.Keys)
            {
                var module = _modules[moduleKey];
                var appButton = CreateAppButton(module.ModuleName, moduleKey);
                appsPanel.Controls.Add(appButton);
            }

            // Компоновка
            var mainTable = new TableLayoutPanel();
            mainTable.Dock = DockStyle.Fill;
            mainTable.RowCount = 4;
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            mainTable.Controls.Add(new Panel(), 0, 0); // Отступ сверху
            mainTable.Controls.Add(titleLabel, 0, 1);
            mainTable.Controls.Add(subtitleLabel, 0, 2);
            mainTable.Controls.Add(appsPanel, 0, 3);

            // Центрируем заголовки
            titleLabel.Anchor = AnchorStyles.None;
            subtitleLabel.Anchor = AnchorStyles.None;
            appsPanel.Anchor = AnchorStyles.None;

            launcherPanel.Controls.Add(mainTable);
            contentPanel.Controls.Add(launcherPanel);

            UpdateStatus("Готов к работе. Выберите приложение");
        }

        // СОЗДАЕМ КНОПКИ ПРИЛОЖЕНИЙ
        private Button CreateAppButton(string appName, string moduleKey)
        {
            var button = new Button
            {
                Text = appName,
                Size = new Size(200, 60),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(10),
                Tag = moduleKey
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            button.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;

            button.Click += (sender, e) =>
            {
                if (sender is Button btn && btn.Tag is string key)
                {
                    SwitchToModule(key);
                }
            };

            return button;
        }

        private void RegisterModule(string key, IModule module)
        {
            module.Initialize();
            _modules[key] = module;

            // Добавление в меню (теперь меню тоже работает)
            var menuItem = new ToolStripMenuItem(module.ModuleName);
            menuItem.Tag = key;
            menuItem.Click += ModuleMenuItem_Click;
            applicationsToolStripMenuItem.DropDownItems.Add(menuItem);
        }

        private IModule CreateStubModule(string name)
        {
            var stubControl = new UserControl();
            var label = new Label
            {
                Text = $"Модуль: {name}\n(будет реализован позже)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            };
            stubControl.Controls.Add(label);

            return new StubModule(name, stubControl);
        }

        // ПЕРЕКЛЮЧЕНИЕ НА МОДУЛЬ - С ПАНЕЛЬЮ ИНСТРУМЕНТОВ
        public void SwitchToModule(string moduleKey)
        {
            if (_modules.TryGetValue(moduleKey, out var module))
            {
                contentPanel.Controls.Clear();
                _currentModule = module;

                module.SetParentContainer(contentPanel);
                contentPanel.Controls.Add(module.ModuleControl);
                module.ModuleControl.Dock = DockStyle.Fill;

                UpdateStatus($"Загружен модуль: {module.ModuleName}");

                var settings = _settingsService.GetSettings();
                settings.WindowState.LastModule = moduleKey;
                _settingsService.SaveSettings();
            }
        }

        // КНОПКА "ВЕРНУТЬСЯ В ЛАУНЧЕР"
        private void AddBackToLauncherButton()
        {
            var backButton = new Button
            {
                Text = "← На главную",
                Size = new Size(100, 30),
                Location = new Point(10, 10),
                BackColor = Color.LightGray,
                FlatStyle = FlatStyle.Flat
            };

            backButton.Click += (sender, e) => ShowLauncherScreen();

            // Добавляем кнопку на модуль (если это не заглушка)
            if (_currentModule?.ModuleControl is UserControl control)
            {
                control.Controls.Add(backButton);
                backButton.BringToFront();
            }
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }

        private void ApplySettings()
        {
            var settings = _settingsService.GetSettings();

            if (!settings.WindowState.IsMaximized)
            {
                this.Size = new Size(settings.WindowState.Width, settings.WindowState.Height);
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void SetupEventHandlers()
        {
            this.FormClosing += (s, e) =>
            {
                foreach (var module in _modules.Values)
                {
                    module.Shutdown();
                }

                var settings = _settingsService.GetSettings();
                if (this.WindowState == FormWindowState.Normal)
                {
                    settings.WindowState.Width = this.Width;
                    settings.WindowState.Height = this.Height;
                }
                settings.WindowState.IsMaximized = (this.WindowState == FormWindowState.Maximized);
                _settingsService.SaveSettings();
            };
        }

        private void ModuleMenuItem_Click(object? sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string moduleKey)
            {
                SwitchToModule(moduleKey);
            }
        }

        private void settingsToolStripButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Диалог настроек будет реализован в следующей версии", "Настройки",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void helpToolStripButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Timecon - Интегрированный пакет приложений\n\n" +
                "Модули:\n" +
                "- Органайзер: Календарь, задачи, контакты\n" +
                "- Медиаплеер: Воспроизведение аудиофайлов\n" +
                "- Текстовый редактор: Редактирование с подсветкой синтаксиса\n" +
                "- Графический редактор: Рисование и редактирование изображений",
                "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void aboutToolStripButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Timecon v1.0\nИнтегрированный пакет приложений\n\n" +
                "Разработано на C# .NET 9 WinForms",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // Временный класс-заглушка для модулей
    public class StubModule : IModule
    {
        private readonly string _name;
        private readonly UserControl _control;

        public StubModule(string name, UserControl control)
        {
            _name = name;
            _control = control;
        }

        public string ModuleName => _name;
        public string ModuleVersion => "1.0";
        public UserControl ModuleControl => _control;

        // Реализуем новые члены интерфейса
        public event Action<IModule> ModuleActivated;

        public void Initialize() { }
        public void Shutdown() { }

        public void SetParentContainer(Panel parentContainer)
        {
            // Для заглушки просто вызываем событие активации
            ModuleActivated?.Invoke(this);
        }
    }
}