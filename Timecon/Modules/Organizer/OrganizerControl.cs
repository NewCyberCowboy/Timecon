using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Timecon.Core.Models;
using Timecon.Core.Services;

namespace Timecon.Modules.Organizer
{
    public partial class OrganizerControl : UserControl
    {
        private readonly SettingsService _settingsService;
        private readonly OrganizerService _organizerService;
        private OrganizerData _data;

        // Основные элементы
        private TabControl mainTabControl;
        private Panel navigationPanel;
        private Button backButton;

        // Элементы для календаря
        private MonthCalendar monthCalendar;
        private ListBox eventsListBox;
        private Button addEventButton;

        // Элементы для задач
        private ListBox tasksListBox;
        private Button addTaskButton;

        // Элементы для контактов
        private ListBox contactsListBox;
        private Button addContactButton;

        public OrganizerControl(SettingsService settingsService)
        {
            _settingsService = settingsService;
            _organizerService = new OrganizerService();
            _data = _organizerService.GetData();

            InitializeComponent();
            LoadData();

            
            _data = _organizerService.GetData();
            LoadEventsForDate(DateTime.Today);
            LoadTasks();
            LoadContacts();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Базовые настройки
            this.Size = new Size(1000, 700);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            CreateNavigationPanel();
            CreateMainInterface();

            this.ResumeLayout(false);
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

        private void CreateNavigationPanel()
        {
            // Панель навигации справа
            navigationPanel = new Panel
            {
                Width = 200,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            // Заголовок навигации
            var navLabel = new Label
            {
                Text = "Навигация",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            // Кнопка "На главную"
            backButton = new RoundedButton
            {
                Text = "🏠 На главную",
                Size = new Size(180, 40),
                Location = new Point(10, 50),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                CornerRadius = 20
            };
            backButton.FlatAppearance.BorderSize = 0;
            backButton.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            backButton.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            backButton.Click += (s, e) => ReturnToLauncher();

            
            
            

            // Разделитель
            var separator1 = new Label
            {
                Text = "Быстрый доступ:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(10, 110)
            };

            // Кнопки быстрого доступа к другим модулям
            var mediaPlayerBtn = new RoundedButton
            {
                Text = "🎵 Медиаплеер",
                Size = new Size(180, 35),
                Location = new Point(10, 140),
                BackColor = Color.White,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            mediaPlayerBtn.FlatAppearance.BorderColor = Color.SteelBlue;
            mediaPlayerBtn.FlatAppearance.BorderSize = 1;
            mediaPlayerBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
            mediaPlayerBtn.Click += (s, e) => SwitchToModule("mediaPlayer");

            var textEditorBtn = new RoundedButton
            {
                Text = "📝 Текстовый редактор",
                Size = new Size(180, 35),
                Location = new Point(10, 185),
                BackColor = Color.White,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            textEditorBtn.FlatAppearance.BorderColor = Color.SteelBlue;
            textEditorBtn.FlatAppearance.BorderSize = 1;
            textEditorBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
            textEditorBtn.Click += (s, e) => SwitchToModule("textEditor");

            var graphicEditorBtn = new RoundedButton
            {
                Text = "🎨 Графический редактор",
                Size = new Size(180, 35),
                Location = new Point(10, 230),
                BackColor = Color.White,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            graphicEditorBtn.FlatAppearance.BorderColor = Color.SteelBlue;
            graphicEditorBtn.FlatAppearance.BorderSize = 1;
            graphicEditorBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
            graphicEditorBtn.Click += (s, e) => SwitchToModule("graphicEditor");

            // Добавляем все элементы в панель навигации
            navigationPanel.Controls.AddRange(new Control[] {
                navLabel, backButton, separator1,
                mediaPlayerBtn, textEditorBtn, graphicEditorBtn
            });

            this.Controls.Add(navigationPanel);
        }

        private void CreateMainInterface()
        {
            // Основная панель контента (занимает все кроме навигации)
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 200, 0)
            };

            // Заголовок модуля
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.SteelBlue,
                Padding = new Padding(0, 0, 200, 0)
            };

            var headerLabel = new Label
            {
                Text = "🗓️ Органайзер",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            headerPanel.Controls.Add(headerLabel);

            // Контейнер для вкладок
            var tabsContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 10, 10)
            };

            mainTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                ItemSize = new Size(120, 30),
                Appearance = TabAppearance.Normal
            };

            CreateCalendarTab();
            CreateTasksTab();
            CreateContactsTab();

            tabsContainer.Controls.Add(mainTabControl);

            // Собираем основную структуру
            contentPanel.Controls.Add(tabsContainer);
            contentPanel.Controls.Add(headerPanel);

            this.Controls.Add(contentPanel);
        }

        private void CreateCalendarTab()
        {
            var tabPage = new TabPage("📅 Календарь");
            tabPage.BackColor = Color.White;

            // Основной контейнер для календаря
            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White
            };

            // Панель для календаря и событий (занимает всё кроме навигации)
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            // Левая панель - календарь
            var leftPanel = new Panel
            {
                Width = 300,
                Dock = DockStyle.Left,
                BackColor = Color.White
            };

            monthCalendar = new MonthCalendar
            {
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 9),
                ShowTodayCircle = true,
                TodayDate = DateTime.Now,
                TitleBackColor = Color.SteelBlue,
                TitleForeColor = Color.White,
                TrailingForeColor = Color.Gray
            };
            monthCalendar.DateChanged += (s, e) => LoadEventsForDate(monthCalendar.SelectionStart);

            addEventButton = new RoundedButton
            {
                Text = "➕ Добавить событие",
                Size = new Size(280, 40),
                Location = new Point(10, 180),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10),
                CornerRadius = 20
            };
            addEventButton.FlatAppearance.BorderSize = 0;
            addEventButton.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            addEventButton.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            addEventButton.Click += (s, e) => AddNewEvent();

            leftPanel.Controls.AddRange(new Control[] { monthCalendar, addEventButton });

            // Правая панель - события
            var rightPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var eventsLabel = new Label
            {
                Text = "События на выбранную дату:",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Location = new Point(20, 20), // ФИКСИРОВАННАЯ позиция
                AutoSize = true
            };

            // КОНТЕЙНЕР для ListBox
            var listContainer = new Panel
            {
                Location = new Point(20, 60), // ФИКСИРОВАННАЯ позиция под заголовком
                Size = new Size(300, 200), // ФИКСИРОВАННЫЙ размер
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            eventsListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.None,
                BackColor = Color.WhiteSmoke
            };

            // Собираем
            listContainer.Controls.Add(eventsListBox);
            rightPanel.Controls.Add(eventsLabel);
            rightPanel.Controls.Add(listContainer);
            rightPanel.Controls.AddRange(new Control[] { eventsLabel, listContainer });
            contentPanel.Controls.AddRange(new Control[] { rightPanel, leftPanel });
            mainContainer.Controls.Add(contentPanel);
            tabPage.Controls.Add(mainContainer);

            mainTabControl.TabPages.Add(tabPage);
        }

        private void CreateTasksTab()
        {
            var tabPage = new TabPage("✅ Задачи");
            tabPage.BackColor = Color.White;
            tabPage.Padding = new Padding(15);

            var mainPanel = new Panel { Dock = DockStyle.Fill };

            // Header с кнопкой
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(0, 0, 220, 0)
            };

            var tasksLabel = new Label
            {
                Text = "Список задач",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft
            };

            addTaskButton = new RoundedButton
            {
                Text = "➕ Новая задача",
                Size = new Size(150, 35),
                Dock = DockStyle.Right,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            addTaskButton.FlatAppearance.BorderSize = 0;
            addTaskButton.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            addTaskButton.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            addTaskButton.Click += (s, e) => AddNewTask();

            headerPanel.Controls.AddRange(new Control[] { tasksLabel, addTaskButton });

            // Контейнер для списка задач
            var listContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 220, 0),
                BackColor = Color.White
            };

            tasksListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };

            // Добавляем обработчик двойного клика для отметки выполнения
            tasksListBox.DoubleClick += (s, e) =>
            {
                if (tasksListBox.SelectedIndex != -1)
                {
                    var selectedText = tasksListBox.SelectedItem?.ToString();
                    if (!string.IsNullOrEmpty(selectedText) && selectedText.Contains("⏳"))
                    {
                        // Находим задачу по тексту
                        var taskTitle = selectedText.Substring(4).Trim(); // Убираем эмодзи
                        var task = _data.Tasks.FirstOrDefault(t =>
                            selectedText.Contains(t.Title) && !t.IsCompleted);

                        if (task != null)
                        {
                            task.IsCompleted = true;
                            _organizerService.SaveData();
                            _data = _organizerService.GetData();
                            LoadTasks();
                        }
                    }
                }
            };

            listContainer.Controls.Add(tasksListBox);
            mainPanel.Controls.AddRange(new Control[] { listContainer, headerPanel });
            tabPage.Controls.Add(mainPanel);

            mainTabControl.TabPages.Add(tabPage);
        }

        private void CreateContactsTab()
        {
            var tabPage = new TabPage("👥 Контакты");
            tabPage.BackColor = Color.White;
            tabPage.Padding = new Padding(15);

            var mainPanel = new Panel { Dock = DockStyle.Fill };

            // Header с кнопкой
            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(0, 0, 220, 0) // Отступ справа для панели навигации
            };

            var contactsLabel = new Label
            {
                Text = "Список контактов",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                Dock = DockStyle.Left,
                TextAlign = ContentAlignment.MiddleLeft
            };

            addContactButton = new RoundedButton
            {
                Text = "➕ Новый контакт",
                Size = new Size(150, 35),
                Dock = DockStyle.Right,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            addContactButton.FlatAppearance.BorderSize = 0;
            addContactButton.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
            addContactButton.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            addContactButton.Click += (s, e) => AddNewContact();

            headerPanel.Controls.AddRange(new Control[] { contactsLabel, addContactButton });

            // Контейнер для списка контактов с правильными границами
            var listContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 220, 0), // Отступ справа для панели навигации
                BackColor = Color.White
            };

            contactsListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.WhiteSmoke
            };

            listContainer.Controls.Add(contactsListBox);
            mainPanel.Controls.AddRange(new Control[] { listContainer, headerPanel });
            tabPage.Controls.Add(mainPanel);

            mainTabControl.TabPages.Add(tabPage);
        }

        private void ReturnToLauncher()
        {
            // Находим главную форму
            var mainForm = this.FindForm() as MainForm;
            if (mainForm != null)
            {
                // Вызываем метод возврата в лаунчер
                mainForm.ShowLauncherScreen();
            }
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

        private void ShowMessage(string moduleName)
        {
            MessageBox.Show($"Переход к модулю: {moduleName}\n\nЭтот функционал будет реализован позже",
                "Быстрый доступ",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadData()
        {
            LoadEventsForDate(DateTime.Today);
            LoadTasks();
            LoadContacts();
        }

        private void LoadEventsForDate(DateTime date)
        {
            if (eventsListBox == null) return;

            eventsListBox.Items.Clear();
            var daysEvents = _data.Events.Where(e => e.Date.Date == date.Date).ToList();

            if (daysEvents.Any())
            {
                foreach (var eventItem in daysEvents)
                {
                    // Стиль как в задачах - с чекбоксами
                    var time = eventItem.Date.ToString("HH:mm");
                    eventsListBox.Items.Add($"⏰ {time} - {eventItem.Title}");
                }
            }
            else
            {
                eventsListBox.Items.Add("На этот день событий нет");
            }
        }

        private void LoadTasks()
        {
            if (tasksListBox == null) return;

            tasksListBox.Items.Clear();
            var sortedTasks = _data.Tasks.OrderBy(t => t.DueDate).ThenBy(t => t.Priority).ToList();

            if (sortedTasks.Any())
            {
                foreach (var task in sortedTasks)
                {
                    var statusIcon = task.IsCompleted ? "✅" : "⏳";
                    var priorityIcon = task.Priority switch
                    {
                        "High" => "🔴",
                        "Medium" => "🟡",
                        "Low" => "🟢",
                        _ => "⚪"
                    };

                    tasksListBox.Items.Add($"{statusIcon} {priorityIcon} {task.Title}");
                    tasksListBox.Items.Add($"   📅 Срок: {task.DueDate:dd.MM.yyyy}");
                    if (!string.IsNullOrEmpty(task.Description))
                    {
                        tasksListBox.Items.Add($"   📝 {task.Description}");
                    }
                    tasksListBox.Items.Add(""); // Пустая строка для разделения
                }
            }
            else
            {
                tasksListBox.Items.Add("Задач пока нет");
                tasksListBox.Items.Add("Нажмите 'Новая задача' чтобы создать первую");
                tasksListBox.Items.Add("");
            }
        }

        private void LoadContacts()
        {
            if (contactsListBox == null) return;

            contactsListBox.Items.Clear();
            var sortedContacts = _data.Contacts.OrderBy(c => c.Name).ToList();

            if (sortedContacts.Any())
            {
                foreach (var contact in sortedContacts)
                {
                    contactsListBox.Items.Add($"👤 {contact.Name}");
                    if (!string.IsNullOrEmpty(contact.Phone))
                        contactsListBox.Items.Add($"   📞 {contact.Phone}");
                    if (!string.IsNullOrEmpty(contact.Email))
                        contactsListBox.Items.Add($"   📧 {contact.Email}");
                    if (!string.IsNullOrEmpty(contact.Address))
                        contactsListBox.Items.Add($"   📍 {contact.Address}");
                    if (!string.IsNullOrEmpty(contact.Notes))
                        contactsListBox.Items.Add($"   📋 {contact.Notes}");
                    contactsListBox.Items.Add(""); // Пустая строка для разделения
                }
            }
            else
            {
                contactsListBox.Items.Add("Контактов пока нет");
                contactsListBox.Items.Add("Нажмите 'Новый контакт' чтобы добавить первый");
                contactsListBox.Items.Add("");
            }
        }

        private void AddNewEvent()
        {
            using var form = new Form
            {
                Text = "Добавить событие",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var titleLabel = new Label { Text = "Название:", Location = new Point(10, 20), AutoSize = true };
            var titleTextBox = new TextBox { Location = new Point(120, 20), Size = new Size(250, 20) };

            var descLabel = new Label { Text = "Описание:", Location = new Point(10, 60), AutoSize = true };
            var descTextBox = new TextBox { Location = new Point(120, 60), Size = new Size(250, 60), Multiline = true, Height = 60 };

            var dateLabel = new Label { Text = "Дата:", Location = new Point(10, 140), AutoSize = true };
            var datePicker = new DateTimePicker { Location = new Point(120, 140), Value = monthCalendar.SelectionStart };

            var saveButton = new Button { Text = "Сохранить", Location = new Point(120, 200), Size = new Size(100, 30), BackColor = Color.SteelBlue, ForeColor = Color.White };
            var cancelButton = new Button { Text = "Отмена", Location = new Point(230, 200), Size = new Size(100, 30) };

            saveButton.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(titleTextBox.Text))
                {
                    var newEvent = new CalendarEvent
                    {
                        Title = titleTextBox.Text,
                        Description = descTextBox.Text,
                        Date = datePicker.Value
                    };
                    _organizerService.AddEvent(newEvent);
                    LoadEventsForDate(datePicker.Value);
                    form.Close();
                }
                else
                {
                    MessageBox.Show("Введите название события", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            cancelButton.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[] { titleLabel, titleTextBox, descLabel, descTextBox, dateLabel, datePicker, saveButton, cancelButton });
            form.ShowDialog();
        }

        private void AddNewTask()
        {
            using var form = new Form
            {
                Text = "Добавить задачу",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var titleLabel = new Label { Text = "Задача:", Location = new Point(10, 20), AutoSize = true };
            var titleTextBox = new TextBox { Location = new Point(120, 20), Size = new Size(250, 20) };

            var descLabel = new Label { Text = "Описание:", Location = new Point(10, 60), AutoSize = true };
            var descTextBox = new TextBox { Location = new Point(120, 60), Size = new Size(250, 60), Multiline = true, Height = 60 };

            var dueDateLabel = new Label { Text = "Срок:", Location = new Point(10, 140), AutoSize = true };
            var dueDatePicker = new DateTimePicker { Location = new Point(120, 140), Value = DateTime.Today.AddDays(1) };

            var priorityLabel = new Label { Text = "Приоритет:", Location = new Point(10, 180), AutoSize = true };
            var priorityComboBox = new ComboBox
            {
                Location = new Point(120, 180),
                Size = new Size(150, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            priorityComboBox.Items.AddRange(new[] { "Low", "Medium", "High" });
            priorityComboBox.SelectedIndex = 1; // Medium

            var saveButton = new Button { Text = "Сохранить", Location = new Point(120, 220), Size = new Size(100, 30), BackColor = Color.SteelBlue, ForeColor = Color.White };
            var cancelButton = new Button { Text = "Отмена", Location = new Point(230, 220), Size = new Size(100, 30) };

            saveButton.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(titleTextBox.Text))
                {
                    var newTask = new TaskItem
                    {
                        Title = titleTextBox.Text,
                        Description = descTextBox.Text,
                        DueDate = dueDatePicker.Value,
                        IsCompleted = false,
                        Priority = priorityComboBox.SelectedItem?.ToString() ?? "Medium"
                    };
                    _organizerService.AddTask(newTask);
                    _data = _organizerService.GetData(); // Обновляем данные
                    LoadTasks(); // Перезагружаем список
                    form.Close();
                }
                else
                {
                    MessageBox.Show("Введите описание задачи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            cancelButton.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[] {
        titleLabel, titleTextBox,
        descLabel, descTextBox,
        dueDateLabel, dueDatePicker,
        priorityLabel, priorityComboBox,
        saveButton, cancelButton
    });
            form.ShowDialog();
        }

        private void AddNewContact()
        {
            using var form = new Form
            {
                Text = "Добавить контакт",
                Size = new Size(400, 300),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var nameLabel = new Label { Text = "Имя:", Location = new Point(10, 20), AutoSize = true };
            var nameTextBox = new TextBox { Location = new Point(120, 20), Size = new Size(250, 20) };

            var phoneLabel = new Label { Text = "Телефон:", Location = new Point(10, 60), AutoSize = true };
            var phoneTextBox = new TextBox { Location = new Point(120, 60), Size = new Size(250, 20) };

            var emailLabel = new Label { Text = "Email:", Location = new Point(10, 100), AutoSize = true };
            var emailTextBox = new TextBox { Location = new Point(120, 100), Size = new Size(250, 20) };

            var addressLabel = new Label { Text = "Адрес:", Location = new Point(10, 140), AutoSize = true };
            var addressTextBox = new TextBox { Location = new Point(120, 140), Size = new Size(250, 20) };

            var saveButton = new Button { Text = "Сохранить", Location = new Point(120, 200), Size = new Size(100, 30), BackColor = Color.SteelBlue, ForeColor = Color.White };
            var cancelButton = new Button { Text = "Отмена", Location = new Point(230, 200), Size = new Size(100, 30) };

            saveButton.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    var newContact = new Contact
                    {
                        Name = nameTextBox.Text,
                        Phone = phoneTextBox.Text,
                        Email = emailTextBox.Text,
                        Address = addressTextBox.Text
                    };
                    _organizerService.AddContact(newContact);
                    _data = _organizerService.GetData(); // Обновляем данные
                    LoadContacts(); // Перезагружаем список
                    form.Close();
                }
                else
                {
                    MessageBox.Show("Введите имя контакта", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            cancelButton.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[] { nameLabel, nameTextBox, phoneLabel, phoneTextBox, emailLabel, emailTextBox, addressLabel, addressTextBox, saveButton, cancelButton });
            form.ShowDialog();
        }
    }
}