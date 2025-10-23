using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Text;
using Timecon.Core.Models;
using Timecon.Core.Services;

namespace Timecon.Modules.TextEditor
{
    public partial class TextEditorControl : UserControl
    {
        private readonly SettingsService _settingsService;
        private readonly TextEditorService _textEditorService;
        private TextEditorSession _session;
        private ToolStripButton wordWrapButton, lineNumbersButton;
        private ToolStripComboBox fontComboBox, fontSizeComboBox;
        private List<TextDocument> documents = new();
        private int documentCounter = 1;
        private int _currentFindPosition = 0;
        private string _lastFindText = "";
        private bool _lastMatchCase = false;
        private bool _lastWholeWord = false;
        private Color _originalSelectionColor = Color.Empty;

        // Основные элементы
        private TabControl documentsTabControl;
        private Panel navigationPanel;
        private Button backButton;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;

        public TextEditorControl(SettingsService settingsService)
        {
            _settingsService = settingsService;
            _textEditorService = new TextEditorService();
            _session = _textEditorService.GetSession();

            InitializeComponent();
            LoadSession();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Базовые настройки
            this.Size = new Size(1000, 700);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            CreateNavigationPanel();
            CreateToolStrip();
            CreateStatusStrip();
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
            var organizerBtn = new RoundedButton
            {
                Text = "🗓️ Органайзер",
                Size = new Size(180, 35),
                Location = new Point(10, 140),
                BackColor = Color.White,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
            organizerBtn.FlatAppearance.BorderColor = Color.SteelBlue;
            organizerBtn.FlatAppearance.BorderSize = 1;
            organizerBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
            organizerBtn.Click += (s, e) => SwitchToModule("organizer");

            var mediaPlayerBtn = new RoundedButton
            {
                Text = "🎵 Медиаплеер",
                Size = new Size(180, 35),
                Location = new Point(10, 185),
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
                organizerBtn, mediaPlayerBtn, graphicEditorBtn
            });

            this.Controls.Add(navigationPanel);
        }

        private void CreateToolStrip()
        {
            toolStrip = new ToolStrip
            {
                Dock = DockStyle.Top,
                BackColor = Color.White,
                GripStyle = ToolStripGripStyle.Hidden
            };

            // Файловые операции
            var newButton = new ToolStripButton("📄 Новый") { Font = new Font("Segoe UI", 9) };
            newButton.Click += (s, e) => CreateNewDocument();

            var openButton = new ToolStripButton("📂 Открыть") { Font = new Font("Segoe UI", 9) };
            openButton.Click += (s, e) => OpenFile();

            var saveButton = new ToolStripButton("💾 Сохранить") { Font = new Font("Segoe UI", 9) };
            saveButton.Click += (s, e) => SaveFile();

            var saveAllButton = new ToolStripButton("💾 Все") { Font = new Font("Segoe UI", 9) };
            saveAllButton.Click += (s, e) => SaveAllFiles();

            toolStrip.Items.Add(newButton);
            toolStrip.Items.Add(openButton);
            toolStrip.Items.Add(saveButton);
            toolStrip.Items.Add(saveAllButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Редактирование
            var cutButton = new ToolStripButton("✂️ Вырезать") { Font = new Font("Segoe UI", 9) };
            cutButton.Click += (s, e) => CutText();

            var copyButton = new ToolStripButton("📋 Копировать") { Font = new Font("Segoe UI", 9) };
            copyButton.Click += (s, e) => CopyText();

            var pasteButton = new ToolStripButton("📝 Вставить") { Font = new Font("Segoe UI", 9) };
            pasteButton.Click += (s, e) => PasteText();

            toolStrip.Items.Add(cutButton);
            toolStrip.Items.Add(copyButton);
            toolStrip.Items.Add(pasteButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Отмена/Повтор
            var undoButton = new ToolStripButton("↩️ Отменить") { Font = new Font("Segoe UI", 9) };
            undoButton.Click += (s, e) => Undo();

            var redoButton = new ToolStripButton("↪️ Повторить") { Font = new Font("Segoe UI", 9) };
            redoButton.Click += (s, e) => Redo();

            toolStrip.Items.Add(undoButton);
            toolStrip.Items.Add(redoButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Настройки текста
            fontComboBox = new ToolStripComboBox
            {
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 120
            };
            fontComboBox.Items.AddRange(new[] { "Consolas", "Courier New", "Arial", "Times New Roman", "Segoe UI" });
            fontComboBox.SelectedIndex = 0;
            fontComboBox.SelectedIndexChanged += (s, e) => ChangeFont();

            fontSizeComboBox = new ToolStripComboBox
            {
                Font = new Font("Segoe UI", 9),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 50
            };
            fontSizeComboBox.Items.AddRange(new[] { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24" });
            fontSizeComboBox.Text = "11";
            fontSizeComboBox.SelectedIndexChanged += (s, e) => ChangeFont();

            wordWrapButton = new ToolStripButton("🔀 Перенос")
            {
                Font = new Font("Segoe UI", 9),
                CheckOnClick = true
            };
            wordWrapButton.Click += (s, e) => ToggleWordWrap();

            lineNumbersButton = new ToolStripButton("🔢 Номера")
            {
                Font = new Font("Segoe UI", 9),
                CheckOnClick = true,
                Checked = true
            };
            lineNumbersButton.Click += (s, e) => ToggleLineNumbers();

            toolStrip.Items.Add(new ToolStripLabel("Шрифт:"));
            toolStrip.Items.Add(fontComboBox);
            toolStrip.Items.Add(new ToolStripLabel("Размер:"));
            toolStrip.Items.Add(fontSizeComboBox);
            toolStrip.Items.Add(wordWrapButton);
            toolStrip.Items.Add(lineNumbersButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Поиск
            var findButton = new ToolStripButton("🔍 Найти") { Font = new Font("Segoe UI", 9) };
            findButton.Click += (s, e) => ShowFindDialog();

            var replaceButton = new ToolStripButton("🔄 Заменить") { Font = new Font("Segoe UI", 9) };
            replaceButton.Click += (s, e) => ShowReplaceDialog();

            toolStrip.Items.Add(findButton);
            toolStrip.Items.Add(replaceButton);

            this.Controls.Add(toolStrip);
        }

        

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                BackColor = Color.White
            };

            var statusLabel = new ToolStripStatusLabel("Готов")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);
        }

        private void CreateMainInterface()
        {
            // Основная панель контента
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(0, 0, 200, 0) // Отступ для навигации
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
                Text = "📝 Текстовый редактор",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            headerPanel.Controls.Add(headerLabel);

            // Контейнер для вкладок документов
            var tabsContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 10, 0)
            };

            documentsTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Appearance = TabAppearance.Normal
            };

            CreateNewDocument();
            documentsTabControl.SelectedIndexChanged += (s, e) => OnTabChanged();

            tabsContainer.Controls.Add(documentsTabControl);

            // Собираем основную структуру
            contentPanel.Controls.Add(tabsContainer);
            contentPanel.Controls.Add(headerPanel);

            this.Controls.Add(contentPanel);
        }

        private void OnTabChanged()
        {
            // Обновляем статус бар при переключении вкладок
            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null)
            {
                UpdateStatusBar(textBox);
            }

            // Обновляем сессию
            if (documentsTabControl.SelectedIndex >= 0)
            {
                _session.ActiveDocumentIndex = documentsTabControl.SelectedIndex;
                _textEditorService.SaveSession();
            }
        }

        private void ReturnToLauncher()
        {
            var mainForm = this.FindForm() as MainForm;
            mainForm?.ShowLauncherScreen();
        }

        private void ShowMessage(string moduleName)
        {
            MessageBox.Show($"Переход к модулю: {moduleName}\n\nЭтот функционал будет реализован позже",
                "Быстрый доступ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadSession()
        {
            // Базовая загрузка сессии
        }

        // Заглушки для методов
        private void CreateNewDocument()
        {
            var doc = new TextDocument
            {
                FileName = $"Новый документ {documentCounter++}",
                Content = ""
            };

            var tabPage = CreateDocumentTab(doc);
            documents.Add(doc);
            documentsTabControl.TabPages.Add(tabPage);
            documentsTabControl.SelectedTab = tabPage;
        }

        private TabPage CreateDocumentTab(TextDocument doc)
        {
            var tabPage = new TabPage(doc.DisplayName)
            {
                BackColor = Color.White,
                Padding = new Padding(0),
                Tag = doc
            };

            // Главная панель
            var mainPanel = new Panel { Dock = DockStyle.Fill };

            // Панель для нумерации строк
            var lineNumbersPanel = new Panel
            {
                Width = lineNumbersButton.Checked ? 40 : 0,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(240, 240, 240),
                Visible = lineNumbersButton.Checked
            };

            // Текстовое поле
            var textBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font(fontComboBox.Text, float.Parse(fontSizeComboBox.Text)),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                WordWrap = wordWrapButton.Checked,
                AcceptsTab = true
            };

            textBox.Text = doc.Content;
            textBox.TextChanged += (s, e) => OnTextChanged(doc, textBox, tabPage);
            textBox.SelectionChanged += (s, e) => UpdateStatusBar(textBox);
            textBox.KeyDown += (s, e) => HandleKeyShortcuts(e);

            textBox.ContextMenuStrip = CreateTextContextMenu();

            // Собираем структуру
            mainPanel.Controls.Add(textBox);
            mainPanel.Controls.Add(lineNumbersPanel);
            tabPage.Controls.Add(mainPanel);

            return tabPage;
        }

        private void UpdateStatusBar(RichTextBox textBox)
        {
            if (textBox != null && statusStrip.Items.Count > 0)
            {
                int line = textBox.GetLineFromCharIndex(textBox.SelectionStart) + 1;
                int column = textBox.SelectionStart - textBox.GetFirstCharIndexFromLine(line - 1) + 1;

                var statusLabel = statusStrip.Items[0] as ToolStripStatusLabel;
                if (statusLabel != null)
                {
                    statusLabel.Text = $"Строка: {line}, Колонка: {column} | Готов";
                }
            }
        }

        private void OnTextChanged(TextDocument doc, RichTextBox textBox, TabPage tabPage)
        {
            doc.Content = textBox.Text;
            doc.IsModified = true;
            tabPage.Text = doc.DisplayName;

            // Полностью сбрасываем поиск при изменении текста
            ResetSearchState();

            // Авто-сохранение если включено
            if (_settingsService.GetSettings().TextEditor.AutoSave)
            {
                _textEditorService.SaveSession();
            }
        }

        private void ResetSearchState()
        {
            _currentFindPosition = 0;
            _lastFindText = "";
            _lastMatchCase = false;
            _lastWholeWord = false;

            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null && _originalSelectionColor != Color.Empty)
            {
                textBox.SelectionBackColor = _originalSelectionColor;
                _originalSelectionColor = Color.Empty;
            }
        }

        private void HandleKeyShortcuts(KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.S:
                        if (e.Shift) SaveAllFiles();
                        else _ = SaveFile();
                        e.Handled = true;
                        break;
                    case Keys.W:
                        CloseCurrentTab();
                        e.Handled = true;
                        break;
                    case Keys.Tab:
                        NextTab();
                        e.Handled = true;
                        break;
                    case Keys.F:
                        ShowFindDialog();
                        e.Handled = true;
                        break;
                    case Keys.H:
                        ShowReplaceDialog();
                        e.Handled = true;
                        break;
                }
            }
        }

        private void ChangeFont()
        {
            foreach (TabPage tab in documentsTabControl.TabPages)
            {
                RichTextBox textBox = FindTextBoxInTab(tab);
                if (textBox != null)
                {
                    var fontName = fontComboBox.SelectedItem?.ToString() ?? "Consolas";
                    if (float.TryParse(fontSizeComboBox.Text, out float fontSize))
                    {
                        textBox.Font = new Font(fontName, fontSize);
                    }
                }
            }
        }

        private void ToggleWordWrap()
        {
            foreach (TabPage tab in documentsTabControl.TabPages)
            {
                // Ищем RichTextBox в структуре контролов
                RichTextBox textBox = FindTextBoxInTab(tab);
                if (textBox != null)
                {
                    textBox.WordWrap = wordWrapButton.Checked;
                }
            }
        }

        private RichTextBox FindTextBoxInTab(TabPage tab)
        {
            if (tab == null) return null;

            // Рекурсивно ищем RichTextBox в контролах
            return FindRichTextBoxRecursive(tab);
        }

        private RichTextBox FindRichTextBoxRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is RichTextBox rtb)
                {
                    return rtb;
                }

                var found = FindRichTextBoxRecursive(control);
                if (found != null)
                {
                    return found;
                }
            }
            return null;
        }


        private void ToggleLineNumbers()
        {
            foreach (TabPage tab in documentsTabControl.TabPages)
            {
                if (tab.Controls[0]?.Controls[0] is Panel linePanel)
                {
                    linePanel.Visible = lineNumbersButton.Checked;
                }
            }
        }

        private void CloseCurrentTab()
        {
            if (documentsTabControl.TabPages.Count > 0)
            {
                var currentTab = documentsTabControl.SelectedTab;
                if (currentTab?.Tag is TextDocument doc)
                {
                    if (doc.IsModified)
                    {
                        var result = MessageBox.Show(
                            $"Сохранить изменения в {doc.FileName}?",
                            "Подтверждение",
                            MessageBoxButtons.YesNoCancel,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            SaveFile();
                        }
                        else if (result == DialogResult.Cancel)
                        {
                            return;
                        }
                    }

                    documents.Remove(doc);
                    documentsTabControl.TabPages.Remove(currentTab);
                }
            }
        }

        private void CloseAllTabs()
        {
            while (documentsTabControl.TabPages.Count > 0)
            {
                documentsTabControl.SelectedIndex = 0;
                CloseCurrentTab();
            }
        }

        private void CloseOtherTabs()
        {
            var currentTab = documentsTabControl.SelectedTab;
            for (int i = documentsTabControl.TabPages.Count - 1; i >= 0; i--)
            {
                if (documentsTabControl.TabPages[i] != currentTab)
                {
                    documentsTabControl.SelectedIndex = i;
                    CloseCurrentTab();
                }
            }
        }

        private void NextTab()
        {
            if (documentsTabControl.TabPages.Count > 1)
            {
                var nextIndex = (documentsTabControl.SelectedIndex + 1) % documentsTabControl.TabPages.Count;
                documentsTabControl.SelectedIndex = nextIndex;
            }
        }

        private async void SaveAllFiles()
        {
            foreach (var doc in documents.Where(d => d.IsModified))
            {
                try
                {
                    if (!string.IsNullOrEmpty(doc.FilePath))
                    {
                        await File.WriteAllTextAsync(doc.FilePath, doc.Content, Encoding.UTF8);
                        doc.IsModified = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения {doc.FileName}: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // Обновляем заголовки всех вкладок
            for (int i = 0; i < documentsTabControl.TabPages.Count; i++)
            {
                if (documentsTabControl.TabPages[i].Tag is TextDocument doc)
                {
                    UpdateTabTitle(documentsTabControl.TabPages[i], doc);
                }
            }

            MessageBox.Show("Все файлы сохранены", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private ContextMenuStrip CreateTextContextMenu()
        {
            var menu = new ContextMenuStrip();

            var cutItem = new ToolStripMenuItem("Вырезать");
            cutItem.Click += (s, e) => CutText();

            var copyItem = new ToolStripMenuItem("Копировать");
            copyItem.Click += (s, e) => CopyText();

            var pasteItem = new ToolStripMenuItem("Вставить");
            pasteItem.Click += (s, e) => PasteText();

            var selectAllItem = new ToolStripMenuItem("Выделить всё");
            selectAllItem.Click += (s, e) => SelectAllText();

            menu.Items.AddRange(new ToolStripItem[] { cutItem, copyItem, pasteItem, new ToolStripSeparator(), selectAllItem });
            return menu;
        }

        private void SelectAllText()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            textBox?.SelectAll();
        }

        private void Undo()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            if (textBox?.CanUndo == true)
            {
                textBox.Undo();
            }
            else
            {
                MessageBox.Show("Нечего отменять", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Redo()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            if (textBox != null)
            {
                // Для RichTextBox Redo работает через SendMessage
                const int WM_REDO = 0x0304;
                NativeMethods.SendMessage(textBox.Handle, WM_REDO, IntPtr.Zero, IntPtr.Zero);
            }
        }

        internal static class NativeMethods
        {
            [System.Runtime.InteropServices.DllImport("user32.dll")]
            public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
        }

        private RichTextBox FindTextBoxInCurrentTab()
        {
            var currentTab = documentsTabControl.SelectedTab;
            return currentTab != null ? FindTextBoxInTab(currentTab) : null;
        }

        private TextDocument GetCurrentDocument()
        {
            var currentTab = documentsTabControl.SelectedTab;
            return currentTab?.Tag as TextDocument;
        }

        private void UpdateTabTitle(TabPage tabPage, TextDocument document)
        {
            if (tabPage != null)
            {
                tabPage.Text = document.DisplayName;
            }
        }

        // ДИАЛОГИ ПОИСКА И ЗАМЕНЫ
        private void ShowFindDialog()
        {
            var findForm = new FindReplaceForm(false);
            findForm.FindClicked += (text, matchCase, wholeWord, findNext) =>
                FindText(text, matchCase, wholeWord, findNext);
            findForm.SearchClosed += () => ResetSearchHighlight();
            findForm.ShowDialog();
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




        private void ShowReplaceDialog()
        {
            var replaceForm = new FindReplaceForm(true);
            replaceForm.FindClicked += (text, matchCase, wholeWord, findNext) =>
                FindText(text, matchCase, wholeWord, findNext);
            replaceForm.ReplaceClicked += (findText, replaceText, matchCase, wholeWord) =>
                ReplaceText(findText, replaceText, matchCase, wholeWord);
            replaceForm.ReplaceAllClicked += (findText, replaceText, matchCase, wholeWord) =>
                ReplaceAllText(findText, replaceText, matchCase, wholeWord);
            replaceForm.SearchClosed += () => ResetSearchHighlight();
            replaceForm.ShowDialog();
        }

        private void ResetSearchHighlight()
        {
            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null && _originalSelectionColor != Color.Empty)
            {
                textBox.SelectionBackColor = _originalSelectionColor;
                _originalSelectionColor = Color.Empty;

                // Сбрасываем статус бар
                if (statusStrip.Items.Count > 0)
                {
                    var statusLabel = statusStrip.Items[0] as ToolStripStatusLabel;
                    if (statusLabel != null)
                    {
                        statusLabel.Text = "Готов";
                    }
                }
            }
        }

        private void ReplaceAllText(string findText, string replaceText, bool matchCase, bool wholeWord)
        {
            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null && !string.IsNullOrEmpty(findText))
            {
                // Считаем общее количество перед заменой
                int totalCount = CountOccurrences(textBox.Text, findText, matchCase, wholeWord);

                if (totalCount == 0)
                {
                    MessageBox.Show("Текст для замены не найден", "Замена",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Подтверждение
                var result = MessageBox.Show($"Заменить все {totalCount} вхождений?", "Замена всех",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                // Сохраняем текущую позицию
                int originalPosition = textBox.SelectionStart;

                int replaceCount = 0;
                int startIndex = 0;
                var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

                while (startIndex < textBox.TextLength)
                {
                    int found = textBox.Text.IndexOf(findText, startIndex, comparison);
                    if (found >= 0)
                    {
                        if (wholeWord && !IsWholeWord(textBox.Text, found, findText.Length))
                        {
                            startIndex = found + 1;
                            continue;
                        }

                        textBox.Select(found, findText.Length);
                        textBox.SelectedText = replaceText;
                        replaceCount++;
                        startIndex = found + replaceText.Length;
                    }
                    else
                    {
                        break;
                    }
                }

                // Возвращаем курсор на исходную позицию
                textBox.Select(originalPosition, 0);
                textBox.ScrollToCaret();

                MessageBox.Show($"Заменено {replaceCount} из {totalCount} вхождений", "Замена завершена",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool FindText(string findText, bool matchCase, bool wholeWord, bool findNext = false)
        {
            if (string.IsNullOrEmpty(findText)) return false;

            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null)
            {
                // Восстанавливаем оригинальный цвет выделения
                if (_originalSelectionColor != Color.Empty)
                {
                    textBox.SelectionBackColor = _originalSelectionColor;
                }

                // Сбрасываем поиск если изменились параметры или это новый поиск
                if (!findNext || _lastFindText != findText || _lastMatchCase != matchCase || _lastWholeWord != wholeWord)
                {
                    _currentFindPosition = 0;
                    _lastFindText = findText;
                    _lastMatchCase = matchCase;
                    _lastWholeWord = wholeWord;

                    // Сбрасываем все выделения
                    textBox.Select(0, 0);
                    textBox.SelectionBackColor = textBox.BackColor;
                }

                var options = RichTextBoxFinds.None;
                if (matchCase) options |= RichTextBoxFinds.MatchCase;
                if (wholeWord) options |= RichTextBoxFinds.WholeWord;

                // Ищем от текущей позиции
                int start = findNext ? _currentFindPosition : 0;
                int found = textBox.Find(findText, start, textBox.TextLength, options);

                if (found >= 0)
                {
                    // Сохраняем оригинальный цвет
                    if (_originalSelectionColor == Color.Empty)
                    {
                        _originalSelectionColor = textBox.SelectionBackColor;
                    }

                    // Подсвечиваем найденный текст
                    textBox.Select(found, findText.Length);
                    textBox.SelectionBackColor = Color.Yellow;
                    textBox.ScrollToCaret();

                    // Устанавливаем позицию для следующего поиска
                    _currentFindPosition = found + findText.Length;

                    // Показываем сколько всего найдено
                    ShowFindCount(findText, matchCase, wholeWord, textBox);
                    return true;
                }
                else
                {
                    // Если не нашли, начинаем сначала
                    if (_currentFindPosition > 0)
                    {
                        _currentFindPosition = 0;
                        var result = MessageBox.Show("Поиск завершен. Начать с начала?", "Поиск",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            return FindText(findText, matchCase, wholeWord, false);
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Текст '{findText}' не найден", "Поиск",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return false;
                }
            }
            return false;
        }

        private void ShowFindCount(string findText, bool matchCase, bool wholeWord, RichTextBox textBox)
        {
            // Считаем общее количество вхождений
            int totalCount = CountOccurrences(textBox.Text, findText, matchCase, wholeWord);

            if (totalCount == 0) return;

            // Находим текущий номер - считаем сколько вхождений ДО текущей позиции
            int currentNumber = 0;
            string textBefore = textBox.Text.Substring(0, textBox.SelectionStart);

            // Считаем все вхождения до текущей позиции
            int index = 0;
            var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            while (index < textBefore.Length)
            {
                int found = textBefore.IndexOf(findText, index, comparison);
                if (found == -1) break;

                if (wholeWord)
                {
                    if (IsWholeWord(textBefore, found, findText.Length))
                    {
                        currentNumber++;
                    }
                }
                else
                {
                    currentNumber++;
                }

                index = found + 1;
            }

            // Текущее вхождение = следующее после последнего найденного
            currentNumber++;

            // Обновляем статус бар
            UpdateFindStatus(currentNumber, totalCount, findText);
        }

        private void UpdateFindStatus(int current, int total, string findText)
        {
            if (statusStrip.Items.Count > 0)
            {
                var statusLabel = statusStrip.Items[0] as ToolStripStatusLabel;
                if (statusLabel != null)
                {
                    statusLabel.Text = $"Найдено: '{findText}' - {current} из {total}";

                    // Используем System.Windows.Forms.Timer
                    var timer = new System.Windows.Forms.Timer { Interval = 5000 };
                    timer.Tick += (s, e) =>
                    {
                        if (statusLabel.Text.Contains("Найдено:"))
                        {
                            statusLabel.Text = "Готов";
                        }
                        timer.Stop();
                        timer.Dispose();
                    };
                    timer.Start();
                }
            }
        }

        private int CountOccurrences(string text, string findText, bool matchCase, bool wholeWord)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(findText))
                return 0;

            int count = 0;
            int index = 0;
            var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

            while (index < text.Length)
            {
                int found = text.IndexOf(findText, index, comparison);
                if (found == -1) break;

                if (wholeWord)
                {
                    // Проверяем, что это целое слово
                    if (IsWholeWord(text, found, findText.Length))
                    {
                        count++;
                        index = found + findText.Length; // Перескакиваем через найденное слово
                    }
                    else
                    {
                        index = found + 1; // Продолжаем поиск
                    }
                }
                else
                {
                    count++;
                    index = found + 1; // Продолжаем поиск
                }
            }

            return count;
        }

        private bool IsWholeWord(string text, int index, int length)
        {
            // Проверяем границы слова
            bool isStartBoundary = index == 0 || !char.IsLetterOrDigit(text[index - 1]);
            bool isEndBoundary = (index + length >= text.Length) || !char.IsLetterOrDigit(text[index + length]);

            return isStartBoundary && isEndBoundary;
        }


        private void ReplaceText(string findText, string replaceText, bool matchCase, bool wholeWord)
        {
            var textBox = FindTextBoxInCurrentTab();
            if (textBox != null && textBox.SelectionLength > 0)
            {
                // Проверяем, что выделенный текст совпадает с искомым
                string selectedText = textBox.SelectedText;
                bool isMatch = matchCase
                    ? selectedText.Equals(findText)
                    : selectedText.Equals(findText, StringComparison.OrdinalIgnoreCase);

                if (isMatch)
                {
                    textBox.SelectedText = replaceText;
                }
            }

            // Ищем следующее вхождение
            FindText(findText, matchCase, wholeWord);
        }

        private async void OpenFile()
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt;*.cs;*.html;*.css;*.js;*.json;*.xml)|*.txt;*.cs;*.html;*.css;*.js;*.json;*.xml|Все файлы (*.*)|*.*",
                Title = "Открыть файл",
                Multiselect = true
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var filePath in openDialog.FileNames)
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

                        var tabPage = CreateDocumentTab(doc);
                        documents.Add(doc);
                        documentsTabControl.TabPages.Add(tabPage);
                        documentsTabControl.SelectedTab = tabPage;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка открытия файла {filePath}: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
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

        private async Task SaveFile()
        {
            var currentDoc = GetCurrentDocument();
            if (currentDoc != null)
            {
                try
                {
                    if (string.IsNullOrEmpty(currentDoc.FilePath))
                    {
                        await SaveFileAs();
                    }
                    else
                    {
                        // Определяем кодировку по расширению файла
                        Encoding encoding = GetEncodingForFile(currentDoc.FilePath);

                        await File.WriteAllTextAsync(currentDoc.FilePath, currentDoc.Content, encoding);
                        currentDoc.IsModified = false;
                        UpdateTabTitle(documentsTabControl.SelectedTab, currentDoc);

                        // Показываем сообщение только если это не авто-сохранение
                        if (!_settingsService.GetSettings().TextEditor.AutoSave)
                        {
                            MessageBox.Show($"Файл сохранен: {currentDoc.FilePath}", "Успех",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private Encoding GetEncodingForFile(string filePath)
{
    var extension = Path.GetExtension(filePath).ToLower();
    return extension switch
    {
        ".cs" or ".html" or ".css" or ".js" or ".json" or ".xml" => new UTF8Encoding(true), // UTF-8 с BOM
        _ => new UTF8Encoding(false) // UTF-8 без BOM для текстовых файлов
    };
}

        private async Task SaveFileAs()
        {
            var currentDoc = GetCurrentDocument();
            if (currentDoc != null)
            {
                using var saveDialog = new SaveFileDialog
                {
                    Filter = "Текстовые файлы (*.txt)|*.txt|" +
                             "C# файлы (*.cs)|*.cs|" +
                             "HTML файлы (*.html)|*.html|" +
                             "CSS файлы (*.css)|*.css|" +
                             "JavaScript файлы (*.js)|*.js|" +
                             "JSON файлы (*.json)|*.json|" +
                             "XML файлы (*.xml)|*.xml|" +
                             "Все файлы (*.*)|*.*",
                    FilterIndex = 1,
                    Title = "Сохранить файл как",
                    OverwritePrompt = true,
                    CheckPathExists = true
                };

                // Предлагаем имя файла по умолчанию
                if (!string.IsNullOrEmpty(currentDoc.FileName) && currentDoc.FileName != "Новый документ")
                {
                    saveDialog.FileName = currentDoc.FileName;
                }
                else
                {
                    saveDialog.FileName = "новый_документ.txt";
                }

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    currentDoc.FilePath = saveDialog.FileName;
                    currentDoc.FileName = Path.GetFileName(saveDialog.FileName);
                    currentDoc.Language = DetectLanguage(saveDialog.FileName);

                    // Сохраняем файл
                    await SaveFile();
                }
            }
        }

        private void CutText()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            textBox?.Cut();
        }

        private void CopyText()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            textBox?.Copy();
        }


        private void PasteText()
        {
            RichTextBox textBox = FindTextBoxInCurrentTab();
            textBox?.Paste();
        }

    }
}