using System.ComponentModel;
using System.Drawing.Drawing2D;
using Timecon.Core.Models;
using Timecon.Core.Services;

namespace Timecon.Modules.GraphicEditor
{
    public partial class GraphicEditorControl : UserControl
    {
        private readonly SettingsService _settingsService;
        private readonly GraphicEditorService _graphicEditorService;
        private GraphicEditorSession _session;

        // Основные элементы
        private TabControl documentsTabControl;
        private Panel navigationPanel;
        private Button backButton;
        private ToolStrip toolStrip;
        private ListBox layersListBox;
        private ContextMenuStrip layerContextMenu;
        private Panel toolsPanel;
        private Panel propertiesPanel;
        private Panel layersPanel;
        private StatusStrip statusStrip;
        private readonly string _sessionPath;
        private HistoryManager _historyManager = new HistoryManager();
        private bool _isHistoryOperation = false;

        // Состояние редактора
        private Color _currentColor = Color.Black;
        private Color _secondaryColor = Color.White;
        private int _currentBrushSize = 3;
        private DrawingToolType _currentTool = DrawingToolType.Brush;
        private bool _isDrawing = false;
        private Point _startPoint;
        private Point _lastPoint;
        private Bitmap? _previewBitmap;
        private Graphics? _previewGraphics;

        // Кисти и перья
        private Pen _currentPen;
        private SolidBrush _currentBrush;
        private SolidBrush _fillBrush;
        private Pen _eraserPen;

        // Элементы интерфейса
        private List<Button> _toolButtons = new List<Button>();
        private Label brushSizeLabel;
        private TrackBar brushSizeTrackBar;
        private Button colorPickerButton;
        private Button secondaryColorButton;
        private PictureBox colorPreview;

        public GraphicEditorControl(SettingsService settingsService)
        {
            _settingsService = settingsService;
            _graphicEditorService = new GraphicEditorService();
            _session = _graphicEditorService.GetSession();

            // Инициализируем инструменты ДО создания компонентов
            InitializeDrawingTools();
            InitializeLayersUI();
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

            // Создаем элементы в правильном порядке
            CreateNavigationPanel();
            CreateToolStrip();
            CreateToolsPanel();
            CreatePropertiesPanel();
            CreateLayersPanel();
            CreateStatusStrip();
            CreateMainInterface();

            this.ResumeLayout(false);
        }

        private void InitializeDrawingTools()
        {
            // Инициализируем с проверкой на null
            _currentPen = new Pen(_currentColor, _currentBrushSize);
            _currentPen.StartCap = LineCap.Round;
            _currentPen.EndCap = LineCap.Round;
            _currentPen.LineJoin = LineJoin.Round;

            _currentBrush = new SolidBrush(_currentColor);
            _fillBrush = new SolidBrush(Color.Transparent);

            _eraserPen = new Pen(Color.White, _currentBrushSize);
            _eraserPen.StartCap = LineCap.Round;
            _eraserPen.EndCap = LineCap.Round;
        }

        private void CreateNavigationPanel()
        {
            navigationPanel = new Panel
            {
                Width = 200,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(240, 240, 240),
                Padding = new Padding(10)
            };

            var navLabel = new Label
            {
                Text = "Навигация",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                AutoSize = true,
                Location = new Point(10, 10)
            };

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

            var separator1 = new Label
            {
                Text = "Быстрый доступ:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(10, 110)
            };

            var organizerBtn = CreateNavButton("🗓️ Органайзер", 140);
            var textEditorBtn = CreateNavButton("📝 Текстовый редактор", 185);
            var mediaPlayerBtn = CreateNavButton("🎵 Медиаплеер", 230);

            organizerBtn.Click += (s, e) => SwitchToModule("organizer");
            textEditorBtn.Click += (s, e) => SwitchToModule("textEditor");
            mediaPlayerBtn.Click += (s, e) => SwitchToModule("mediaPlayer");

            navigationPanel.Controls.AddRange(new Control[] {
                navLabel, backButton, separator1,
                organizerBtn, textEditorBtn, mediaPlayerBtn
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

            var saveAsButton = new ToolStripButton("💾 Сохранить как") { Font = new Font("Segoe UI", 9) };
            saveAsButton.Click += (s, e) => SaveFileAs();

            var saveAllButton = new ToolStripButton("💾 Все") { Font = new Font("Segoe UI", 9) };
            saveAllButton.Click += (s, e) => SaveAllFiles();

            toolStrip.Items.Add(newButton);
            toolStrip.Items.Add(openButton);
            toolStrip.Items.Add(saveButton);
            toolStrip.Items.Add(saveAsButton);
            toolStrip.Items.Add(saveAllButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Правка
            var undoButton = new ToolStripButton("↩️ Отменить") { Font = new Font("Segoe UI", 9) };
            undoButton.Click += (s, e) => Undo();

            var redoButton = new ToolStripButton("↪️ Повторить") { Font = new Font("Segoe UI", 9) };
            redoButton.Click += (s, e) => Redo();

            toolStrip.Items.Add(undoButton);
            toolStrip.Items.Add(redoButton);
            toolStrip.Items.Add(new ToolStripSeparator());

            // Изображение
            var resizeButton = new ToolStripButton("📐 Размер холста") { Font = new Font("Segoe UI", 9) };
            resizeButton.Click += (s, e) => ResizeCanvas();

            toolStrip.Items.Add(resizeButton);

            this.Controls.Add(toolStrip);
        }

        private void CreateToolsPanel()
        {
            toolsPanel = new Panel
            {
                Width = 70,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };

            // Массив инструментов
            var tools = new[]
            {
                new { Type = DrawingToolType.Brush, Icon = "🖌️", Name = "Кисть" },
                new { Type = DrawingToolType.Pencil, Icon = "✏️", Name = "Карандаш" },
                new { Type = DrawingToolType.Eraser, Icon = "🧹", Name = "Ластик" },
                new { Type = DrawingToolType.Fill, Icon = "🪣", Name = "Заливка" },
                new { Type = DrawingToolType.Rectangle, Icon = "⬜", Name = "Прямоугольник" },
                new { Type = DrawingToolType.Ellipse, Icon = "⭕", Name = "Эллипс" },
                new { Type = DrawingToolType.Line, Icon = "📏", Name = "Линия" },
                new { Type = DrawingToolType.Selection, Icon = "🔍", Name = "Выделение" }
            };

            for (int i = 0; i < tools.Length; i++)
            {
                var tool = tools[i];
                var button = new Button
                {
                    Text = tool.Icon,
                    Size = new Size(50, 50),
                    Location = new Point(5, 5 + i * 55),
                    Font = new Font("Segoe UI", 12),
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = tool.Type
                };

                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Color.LightGray;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 255);
                button.FlatAppearance.MouseDownBackColor = Color.SteelBlue;

                button.Click += (s, e) => SelectTool((DrawingToolType)button.Tag);

                // Подсказка
                var toolTip = new ToolTip();
                toolTip.SetToolTip(button, tool.Name);

                toolsPanel.Controls.Add(button);
                _toolButtons.Add(button);
            }

            // Выбираем кисть по умолчанию
            if (_toolButtons.Count > 0)
            {
                SelectTool(DrawingToolType.Brush);
            }

            this.Controls.Add(toolsPanel);
        }

        private void CreatePropertiesPanel()
        {
            propertiesPanel = new Panel
            {
                Width = 200,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(250, 250, 250),
                Padding = new Padding(10)
            };

            var propsLabel = new Label
            {
                Text = "Свойства",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            // Выбор основного цвета
            var colorLabel = new Label
            {
                Text = "Основной цвет:",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 50)
            };

            colorPickerButton = new Button
            {
                Size = new Size(30, 30),
                Location = new Point(120, 45),
                BackColor = _currentColor,
                FlatStyle = FlatStyle.Flat
            };
            colorPickerButton.FlatAppearance.BorderSize = 1;
            colorPickerButton.FlatAppearance.BorderColor = Color.Black;
            colorPickerButton.Click += (s, e) => ShowColorDialog(true);

            // Выбор дополнительного цвета
            var secondaryColorLabel = new Label
            {
                Text = "Фоновый цвет:",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 90)
            };

            secondaryColorButton = new Button
            {
                Size = new Size(30, 30),
                Location = new Point(120, 85),
                BackColor = _secondaryColor,
                FlatStyle = FlatStyle.Flat
            };
            secondaryColorButton.FlatAppearance.BorderSize = 1;
            secondaryColorButton.FlatAppearance.BorderColor = Color.Black;
            secondaryColorButton.Click += (s, e) => ShowColorDialog(false);

            // Превью смешивания цветов
            colorPreview = new PictureBox
            {
                Size = new Size(50, 20),
                Location = new Point(70, 125),
                BorderStyle = BorderStyle.FixedSingle
            };
            UpdateColorPreview();

            // Размер кисти
            brushSizeLabel = new Label
            {
                Text = $"Размер: {_currentBrushSize}px",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 160)
            };

            brushSizeTrackBar = new TrackBar
            {
                Location = new Point(10, 185),
                Size = new Size(170, 45),
                Minimum = 1,
                Maximum = 50,
                Value = _currentBrushSize,
                TickStyle = TickStyle.None
            };
            brushSizeTrackBar.Scroll += (s, e) => UpdateBrushSize(brushSizeTrackBar.Value);

            propertiesPanel.Controls.AddRange(new Control[] {
                propsLabel, colorLabel, colorPickerButton,
                secondaryColorLabel, secondaryColorButton, colorPreview,
                brushSizeLabel, brushSizeTrackBar
            });

            this.Controls.Add(propertiesPanel);
        }

        private void CreateLayersPanel()
        {
            layersPanel = new Panel
            {
                Width = 200,
                Dock = DockStyle.Right,
                BackColor = Color.FromArgb(250, 250, 250),
                Padding = new Padding(10)
            };

            var layersLabel = new Label
            {
                Text = "Слои",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.DarkSlateGray,
                AutoSize = true,
                Location = new Point(10, 10)
            };

            // Панель кнопок управления слоями
            var layersToolPanel = new Panel
            {
                Height = 40,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 5, 0, 5)
            };

            var addLayerButton = CreateLayerButton("+", "Добавить слой", 5);
            var deleteLayerButton = CreateLayerButton("🗑️", "Удалить слой", 35);
            var duplicateLayerButton = CreateLayerButton("📋", "Дублировать слой", 65);
            var mergeLayerButton = CreateLayerButton("🔗", "Объединить слой", 95);

            addLayerButton.Click += (s, e) => AddNewLayer();
            deleteLayerButton.Click += (s, e) => DeleteCurrentLayer();
            duplicateLayerButton.Click += (s, e) => DuplicateCurrentLayer();
            mergeLayerButton.Click += (s, e) => MergeCurrentLayer();

            layersToolPanel.Controls.AddRange(new Control[] {
        addLayerButton, deleteLayerButton, duplicateLayerButton, mergeLayerButton
    });

            // Контейнер для списка слоев
            var layersListContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Top = 60
            };

            // Создаем ListBox для отображения слоев
            layersListBox = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30
            };
            layersListBox.DrawItem += LayersListBox_DrawItem;
            layersListBox.SelectedIndexChanged += LayersListBox_SelectedIndexChanged;
            layersListBox.MouseDown += LayersListBox_MouseDown;

            layersListContainer.Controls.Add(layersListBox);

            layersPanel.Controls.AddRange(new Control[] {
        layersLabel, layersToolPanel, layersListContainer
    });

            this.Controls.Add(layersPanel);
        }

        private Button CreateLayerButton(string text, string tooltip, int left)
        {
            var button = new Button
            {
                Text = text,
                Size = new Size(25, 25),
                Location = new Point(left, 5),
                Font = new Font("Segoe UI", 8),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.LightGray;

            var toolTip = new ToolTip();
            toolTip.SetToolTip(button, tooltip);

            return button;
        }

        private void InitializeLayersUI()
        {
            // Контекстное меню для слоев
            layerContextMenu = new ContextMenuStrip();

            var renameItem = new ToolStripMenuItem("Переименовать");
            var deleteItem = new ToolStripMenuItem("Удалить");
            var duplicateItem = new ToolStripMenuItem("Дублировать");
            var mergeDownItem = new ToolStripMenuItem("Объединить с нижним");
            var moveUpItem = new ToolStripMenuItem("Переместить вверх");
            var moveDownItem = new ToolStripMenuItem("Переместить вниз");

            renameItem.Click += (s, e) => RenameSelectedLayer();
            deleteItem.Click += (s, e) => DeleteCurrentLayer();
            duplicateItem.Click += (s, e) => DuplicateCurrentLayer();
            mergeDownItem.Click += (s, e) => MergeLayerDown();
            moveUpItem.Click += (s, e) => MoveLayerUp();
            moveDownItem.Click += (s, e) => MoveLayerDown();

            layerContextMenu.Items.AddRange(new ToolStripItem[] {
        renameItem, deleteItem, duplicateItem, new ToolStripSeparator(),
        mergeDownItem, new ToolStripSeparator(), moveUpItem, moveDownItem
    });
        }

        private void LayersListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var doc = GetCurrentDocument();
            if (doc == null || e.Index >= doc.Layers.Count) return;

            var layer = doc.Layers[e.Index];

            e.DrawBackground();

            // Рисуем иконку видимости
            var visibilityIcon = layer.IsVisible ? "👁️" : "🚫";
            var visibilityRect = new Rectangle(e.Bounds.Left + 2, e.Bounds.Top + 5, 20, 20);
            TextRenderer.DrawText(e.Graphics, visibilityIcon, e.Font, visibilityRect, e.ForeColor);

            // Рисуем имя слоя
            var nameRect = new Rectangle(e.Bounds.Left + 25, e.Bounds.Top, e.Bounds.Width - 50, e.Bounds.Height);
            var name = layer.Name;
            if (e.Index == doc.ActiveLayerIndex)
            {
                name = $"{name} ✓";
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(220, 240, 255)), e.Bounds);
            }

            TextRenderer.DrawText(e.Graphics, name, e.Font, nameRect, e.ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            // Рисуем индикатор блокировки
            if (layer.IsLocked)
            {
                var lockRect = new Rectangle(e.Bounds.Right - 20, e.Bounds.Top + 5, 20, 20);
                TextRenderer.DrawText(e.Graphics, "🔒", e.Font, lockRect, e.ForeColor);
            }

            e.DrawFocusRectangle();
        }

        private void LayersListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var doc = GetCurrentDocument();
            if (doc != null && layersListBox.SelectedIndex >= 0 && layersListBox.SelectedIndex < doc.Layers.Count)
            {
                doc.ActiveLayerIndex = layersListBox.SelectedIndex;
                UpdateCanvasImage(doc, FindCanvasForDocument(doc));
                UpdateStatusBar($"Активный слой: {doc.Layers[doc.ActiveLayerIndex].Name}");
            }
        }

        private void LayersListBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var index = layersListBox.IndexFromPoint(e.Location);
                if (index >= 0)
                {
                    layersListBox.SelectedIndex = index;
                    layerContextMenu.Show(layersListBox, e.Location);
                }
            }
            else if (e.Button == MouseButtons.Left)
            {
                var index = layersListBox.IndexFromPoint(e.Location);
                if (index >= 0)
                {
                    var doc = GetCurrentDocument();
                    if (doc != null && index < doc.Layers.Count)
                    {
                        // Переключаем видимость при клике на иконку
                        var iconRect = new Rectangle(layersListBox.Location.X + 2,
                            layersListBox.ItemHeight * index + 2, 20, 20);

                        if (iconRect.Contains(e.Location))
                        {
                            doc.Layers[index].IsVisible = !doc.Layers[index].IsVisible;
                            layersListBox.Invalidate();
                            UpdateCanvasImage(doc, FindCanvasForDocument(doc));
                        }
                    }
                }
            }
        }


        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                BackColor = Color.White
            };

            var statusLabel = new ToolStripStatusLabel("Готов к рисованию")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var positionLabel = new ToolStripStatusLabel("X: 0, Y: 0")
            {
                TextAlign = ContentAlignment.MiddleRight
            };

            statusStrip.Items.Add(statusLabel);
            statusStrip.Items.Add(positionLabel);

            this.Controls.Add(statusStrip);
        }

        private void CreateMainInterface()
        {
            var contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Gray,
                Padding = new Padding(70, 0, 400, 0) // Отступы для панелей инструментов
            };

            var headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.SteelBlue
            };

            var headerLabel = new Label
            {
                Text = "🎨 Графический редактор",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            headerPanel.Controls.Add(headerLabel);

            var tabsContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };

            documentsTabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Appearance = TabAppearance.Normal
            };

            // Создаем первый документ только если нет ошибок
            try
            {
                CreateNewDocument();
                documentsTabControl.SelectedIndexChanged += (s, e) => OnTabChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания документа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            tabsContainer.Controls.Add(documentsTabControl);
            contentPanel.Controls.Add(tabsContainer);
            contentPanel.Controls.Add(headerPanel);

            this.Controls.Add(contentPanel);
        }

        private void SelectTool(DrawingToolType tool)
        {
            _currentTool = tool;

            // Сбрасываем выделение всех кнопок
            foreach (var button in _toolButtons)
            {
                if (button != null)
                {
                    button.BackColor = Color.White;
                    button.ForeColor = Color.Black;
                }
            }

            // Выделяем активную кнопку
            var activeButton = _toolButtons.FirstOrDefault(b => b != null && (DrawingToolType)b.Tag == tool);
            if (activeButton != null)
            {
                activeButton.BackColor = Color.SteelBlue;
                activeButton.ForeColor = Color.White;
            }

            UpdateStatusBar($"Выбран инструмент: {GetToolName(tool)}");
        }

        private string GetToolName(DrawingToolType tool)
        {
            return tool switch
            {
                DrawingToolType.Brush => "Кисть",
                DrawingToolType.Pencil => "Карандаш",
                DrawingToolType.Eraser => "Ластик",
                DrawingToolType.Fill => "Заливка",
                DrawingToolType.Rectangle => "Прямоугольник",
                DrawingToolType.Ellipse => "Эллипс",
                DrawingToolType.Line => "Линия",
                DrawingToolType.Selection => "Выделение",
                _ => "Неизвестный инструмент"
            };
        }

        private void UpdateBrushSize(int size)
        {
            _currentBrushSize = size;
            if (brushSizeLabel != null)
                brushSizeLabel.Text = $"Размер: {size}px";

            if (_currentPen != null)
                _currentPen.Width = size;

            if (_eraserPen != null)
                _eraserPen.Width = size;

            UpdateStatusBar($"Размер кисти изменен: {size}px");
        }

        private void ShowColorDialog(bool isPrimary)
        {
            using var colorDialog = new ColorDialog
            {
                Color = isPrimary ? _currentColor : _secondaryColor,
                FullOpen = true
            };

            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                if (isPrimary)
                {
                    _currentColor = colorDialog.Color;
                    if (colorPickerButton != null)
                        colorPickerButton.BackColor = _currentColor;

                    if (_currentPen != null)
                        _currentPen.Color = _currentColor;

                    if (_currentBrush != null)
                        _currentBrush.Color = _currentColor;
                }
                else
                {
                    _secondaryColor = colorDialog.Color;
                    if (secondaryColorButton != null)
                        secondaryColorButton.BackColor = _secondaryColor;
                }

                UpdateColorPreview();
                UpdateStatusBar($"Цвет изменен: {colorDialog.Color}");
            }
        }

        private void UpdateColorPreview()
        {
            if (colorPreview == null) return;

            var preview = new Bitmap(50, 20);
            using (var g = Graphics.FromImage(preview))
            {
                g.Clear(_secondaryColor);
                using (var brush = new SolidBrush(Color.FromArgb(128, _currentColor)))
                {
                    g.FillRectangle(brush, 0, 0, 25, 20);
                }
                g.FillRectangle(new SolidBrush(_currentColor), 25, 0, 25, 20);
            }
            colorPreview.Image = preview;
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

        private RoundedButton CreateNavButton(string text, int top)
        {
            return new RoundedButton
            {
                Text = text,
                Size = new Size(180, 35),
                Location = new Point(10, top),
                BackColor = Color.White,
                ForeColor = Color.SteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9),
                CornerRadius = 15
            };
        }

        // ОСНОВНЫЕ МЕТОДЫ РИСОВАНИЯ

        private void CreateNewDocument()
        {
            try
            {
                var doc = _graphicEditorService.CreateNewDocument();
                var tabPage = CreateDocumentTab(doc);
                if (documentsTabControl != null)
                {
                    documentsTabControl.TabPages.Add(tabPage);
                    documentsTabControl.SelectedTab = tabPage;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания нового документа: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private TabPage CreateDocumentTab(GraphicDocument doc)
        {
            var tabPage = new TabPage(doc.DisplayName ?? "Новый документ")
            {
                BackColor = Color.DarkGray,
                Padding = new Padding(1),
                Tag = doc
            };

            var canvasContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true
            };

            var canvas = new PictureBox
            {
                Size = new Size(doc.Width, doc.Height),
                BackColor = Color.White,
                Location = new Point(0, 0)
            };

            // Инициализируем слои с проверкой на null
            if (doc.Layers != null)
            {
                foreach (var layer in doc.Layers)
                {
                    if (layer != null)
                    {
                        _graphicEditorService.InitializeLayer(layer, doc.Width, doc.Height);
                    }
                }
                UpdateCanvasImage(doc, canvas);
            }

            // Обработчики событий мыши
            canvas.MouseDown += (s, e) => Canvas_MouseDown(e, canvas, doc);
            canvas.MouseMove += (s, e) => Canvas_MouseMove(e, canvas, doc);
            canvas.MouseUp += (s, e) => Canvas_MouseUp(e, canvas, doc);
            canvas.MouseEnter += (s, e) => UpdateCursorPosition(Point.Empty, canvas);

            canvasContainer.Controls.Add(canvas);
            tabPage.Controls.Add(canvasContainer);

            return tabPage;
        }

        private void Canvas_MouseDown(MouseEventArgs e, PictureBox canvas, GraphicDocument doc)
        {
            if (e.Button == MouseButtons.Left && doc?.Layers != null)
            {
                _isDrawing = true;
                _startPoint = e.Location;
                _lastPoint = e.Location;

                // Сохраняем состояние в историю при начале рисования
                if (!_isHistoryOperation)
                {
                    _historyManager.PushState(doc, $"Рисование: {GetToolName(_currentTool)}");
                    UpdateUndoRedoButtons();
                }

                // Создаем превью для инструментов фигур
                if (_currentTool == DrawingToolType.Rectangle || _currentTool == DrawingToolType.Ellipse || _currentTool == DrawingToolType.Line)
                {
                    if (canvas.Image != null)
                    {
                        _previewBitmap = new Bitmap(canvas.Image);
                        _previewGraphics = Graphics.FromImage(_previewBitmap);
                        _previewGraphics.SmoothingMode = SmoothingMode.AntiAlias;
                    }
                }
                else if (_currentTool == DrawingToolType.Fill)
                {
                    PerformFill(e.Location, doc);
                }
            }
        }

        private void Canvas_MouseMove(MouseEventArgs e, PictureBox canvas, GraphicDocument doc)
        {
            UpdateCursorPosition(e.Location, canvas);

            if (_isDrawing && doc?.Layers != null && doc.ActiveLayerIndex < doc.Layers.Count)
            {
                var currentLayer = doc.Layers[doc.ActiveLayerIndex];
                if (currentLayer?.Graphics == null) return;

                switch (_currentTool)
                {
                    case DrawingToolType.Brush:
                    case DrawingToolType.Pencil:
                        if (_currentPen != null)
                        {
                            currentLayer.Graphics.DrawLine(_currentPen, _lastPoint, e.Location);
                            _lastPoint = e.Location;
                        }
                        break;

                    case DrawingToolType.Eraser:
                        if (_eraserPen != null)
                        {
                            currentLayer.Graphics.DrawLine(_eraserPen, _lastPoint, e.Location);
                            _lastPoint = e.Location;
                        }
                        break;

                    case DrawingToolType.Rectangle:
                    case DrawingToolType.Ellipse:
                    case DrawingToolType.Line:
                        DrawShapePreview(e.Location, canvas);
                        return; // Не обновляем основной canvas пока рисуем
                }

                UpdateCanvasImage(doc, canvas);
                if (doc != null) doc.IsModified = true;
                UpdateTabTitle(doc);
            }
        }

        private void Canvas_MouseUp(MouseEventArgs e, PictureBox canvas, GraphicDocument doc)
        {
            if (_isDrawing && e.Button == MouseButtons.Left && doc?.Layers != null && doc.ActiveLayerIndex < doc.Layers.Count)
            {
                var currentLayer = doc.Layers[doc.ActiveLayerIndex];
                if (currentLayer?.Graphics != null)
                {
                    // Завершаем рисование фигур
                    if (_currentTool == DrawingToolType.Rectangle || _currentTool == DrawingToolType.Ellipse || _currentTool == DrawingToolType.Line)
                    {
                        DrawFinalShape(e.Location, currentLayer.Graphics);
                        _previewBitmap?.Dispose();
                        _previewGraphics?.Dispose();
                        _previewBitmap = null;
                        _previewGraphics = null;
                    }
                }

                UpdateCanvasImage(doc, canvas);
                if (doc != null) doc.IsModified = true;
                UpdateTabTitle(doc);
                _isDrawing = false;
            }
        }

        private void DrawShapePreview(Point endPoint, PictureBox canvas)
        {
            if (_previewGraphics == null || _previewBitmap == null || canvas.Image == null) return;

            try
            {
                // Восстанавливаем оригинальное изображение
                using (var original = new Bitmap(canvas.Image))
                {
                    _previewGraphics.DrawImage(original, 0, 0);
                }

                // Рисуем превью фигуры
                var rect = GetRectangle(_startPoint, endPoint);

                if (_currentPen != null)
                {
                    switch (_currentTool)
                    {
                        case DrawingToolType.Rectangle:
                            _previewGraphics.DrawRectangle(_currentPen, rect);
                            break;
                        case DrawingToolType.Ellipse:
                            _previewGraphics.DrawEllipse(_currentPen, rect);
                            break;
                        case DrawingToolType.Line:
                            _previewGraphics.DrawLine(_currentPen, _startPoint, endPoint);
                            break;
                    }
                }

                canvas.Image = _previewBitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка рисования превью: {ex.Message}");
            }
        }

        private void DrawFinalShape(Point endPoint, Graphics graphics)
        {
            if (_currentPen == null) return;

            var rect = GetRectangle(_startPoint, endPoint);

            switch (_currentTool)
            {
                case DrawingToolType.Rectangle:
                    graphics.DrawRectangle(_currentPen, rect);
                    break;
                case DrawingToolType.Ellipse:
                    graphics.DrawEllipse(_currentPen, rect);
                    break;
                case DrawingToolType.Line:
                    graphics.DrawLine(_currentPen, _startPoint, endPoint);
                    break;
            }
        }

        private Rectangle GetRectangle(Point start, Point end)
        {
            return new Rectangle(
                Math.Min(start.X, end.X),
                Math.Min(start.Y, end.Y),
                Math.Abs(end.X - start.X),
                Math.Abs(end.Y - start.Y)
            );
        }

        private void PerformFill(Point location, GraphicDocument doc)
        {
            // Базовая реализация заливки
            if (doc?.Layers == null || doc.ActiveLayerIndex >= doc.Layers.Count) return;

            var currentLayer = doc.Layers[doc.ActiveLayerIndex];
            if (currentLayer?.Bitmap == null) return;

            using (var brush = new SolidBrush(_currentColor))
            {
                currentLayer.Graphics?.FillRectangle(brush, location.X - 10, location.Y - 10, 20, 20);
            }

            var canvas = FindCanvasForDocument(doc);
            if (canvas != null)
            {
                UpdateCanvasImage(doc, canvas);
                if (doc != null) doc.IsModified = true;
                UpdateTabTitle(doc);
            }
        }

        private void UpdateCanvasImage(GraphicDocument doc, PictureBox canvas)
        {
            if (doc?.Layers == null || doc.Layers.Count == 0 || canvas == null) return;

            try
            {
                var finalImage = new Bitmap(doc.Width, doc.Height);
                using (var g = Graphics.FromImage(finalImage))
                {
                    g.Clear(Color.White);

                    // Рисуем все видимые слои снизу вверх
                    for (int i = 0; i < doc.Layers.Count; i++)
                    {
                        var layer = doc.Layers[i];
                        if (layer != null && layer.IsVisible && layer.Bitmap != null)
                        {
                            if (layer.Opacity < 1.0f)
                            {
                                // Применяем прозрачность
                                var attributes = new System.Drawing.Imaging.ImageAttributes();
                                var colorMatrix = new System.Drawing.Imaging.ColorMatrix
                                {
                                    Matrix33 = layer.Opacity
                                };
                                attributes.SetColorMatrix(colorMatrix);

                                g.DrawImage(
                                    layer.Bitmap,
                                    new Rectangle(0, 0, layer.Bitmap.Width, layer.Bitmap.Height),
                                    0, 0, layer.Bitmap.Width, layer.Bitmap.Height,
                                    GraphicsUnit.Pixel,
                                    attributes
                                );
                            }
                            else
                            {
                                g.DrawImage(layer.Bitmap, 0, 0);
                            }
                        }
                    }
                }

                // Сохраняем предыдущее изображение для освобождения памяти
                var oldImage = canvas.Image;
                canvas.Image = finalImage;
                oldImage?.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления изображения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private PictureBox? FindCanvasForDocument(GraphicDocument doc)
        {
            if (documentsTabControl == null) return null;

            foreach (TabPage tab in documentsTabControl.TabPages)
            {
                if (tab.Tag == doc && tab.Controls.Count > 0 && tab.Controls[0] is Panel container)
                {
                    if (container.Controls.Count > 0 && container.Controls[0] is PictureBox pictureBox)
                    {
                        return pictureBox;
                    }
                }
            }
            return null;
        }

        private void UpdateCursorPosition(Point location, PictureBox canvas)
        {
            if (statusStrip?.Items.Count >= 2)
            {
                var positionLabel = statusStrip.Items[1] as ToolStripStatusLabel;
                if (positionLabel != null)
                {
                    positionLabel.Text = $"X: {location.X}, Y: {location.Y}";
                }
            }
        }

        private void UpdateStatusBar(string message)
        {
            if (statusStrip?.Items.Count > 0)
            {
                var statusLabel = statusStrip.Items[0] as ToolStripStatusLabel;
                if (statusLabel != null)
                {
                    statusLabel.Text = message;
                }
            }
        }

        // ОСТАЛЬНЫЕ МЕТОДЫ 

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

        private void OnTabChanged()
        {
            // Обновляем интерфейс при переключении вкладок
        }

        private void OpenFile()
        {
            using var openDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|" +
                        "PNG файлы (*.png)|*.png|" +
                        "JPEG файлы (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                        "BMP файлы (*.bmp)|*.bmp|" +
                        "Все файлы (*.*)|*.*",
                Title = "Открыть изображение",
                Multiselect = false
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var doc = _graphicEditorService.OpenDocument(openDialog.FileName);
                    if (doc != null)
                    {
                        var tabPage = CreateDocumentTab(doc);
                        documentsTabControl.TabPages.Add(tabPage);
                        documentsTabControl.SelectedTab = tabPage;
                        RefreshLayersList();

                        _historyManager.Clear();
                        UpdateStatusBar($"Открыт файл: {Path.GetFileName(openDialog.FileName)}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия файла: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile()
        {
            var doc = GetCurrentDocument();
            if (doc == null) return;

            try
            {
                if (string.IsNullOrEmpty(doc.FilePath))
                {
                    SaveFileAs();
                }
                else
                {
                    var success = _graphicEditorService.SaveDocument(doc, doc.FilePath);
                    if (success)
                    {
                        UpdateTabTitle(doc);
                        UpdateStatusBar($"Файл сохранен: {doc.FileName}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveFileAs()
        {
            var doc = GetCurrentDocument();
            if (doc == null) return;

            using var saveDialog = new SaveFileDialog
            {
                Filter = "PNG файлы (*.png)|*.png|" +
                        "JPEG файлы (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                        "BMP файлы (*.bmp)|*.bmp|" +
                        "Все файлы (*.*)|*.*",
                FilterIndex = 1,
                Title = "Сохранить изображение как",
                OverwritePrompt = true
            };

            // Предлагаем имя по умолчанию
            if (!string.IsNullOrEmpty(doc.FileName) && doc.FileName != "Новый рисунок")
            {
                saveDialog.FileName = Path.GetFileNameWithoutExtension(doc.FileName);
            }
            else
            {
                saveDialog.FileName = "рисунок.png";
            }

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var success = _graphicEditorService.SaveDocument(doc, saveDialog.FileName);
                    if (success)
                    {
                        UpdateTabTitle(doc);
                        UpdateStatusBar($"Файл сохранен: {doc.FileName}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveAllFiles()
        {
            foreach (TabPage tab in documentsTabControl.TabPages)
            {
                if (tab.Tag is GraphicDocument doc && doc.IsModified)
                {
                    documentsTabControl.SelectedTab = tab;

                    if (string.IsNullOrEmpty(doc.FilePath))
                    {
                        // Для документов без пути предлагаем сохранить как
                        var result = MessageBox.Show(
                            $"Сохранить документ '{doc.FileName}'?",
                            "Сохранение всех файлов",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            SaveFileAs();
                        }
                    }
                    else
                    {
                        SaveFile();
                    }
                }
            }

            UpdateStatusBar("Все файлы сохранены");
        }


        private void Undo()
        {
            var doc = GetCurrentDocument();
            if (doc != null && _historyManager.CanUndo)
            {
                _isHistoryOperation = true;
                var state = _historyManager.Undo(doc);

                if (state != null)
                {
                    UpdateCanvasImage(doc, FindCanvasForDocument(doc));
                    UpdateStatusBar($"Отменено: {state.Description}");
                    UpdateUndoRedoButtons();
                }
                _isHistoryOperation = false;
            }
            else if (!_historyManager.CanUndo)
            {
                MessageBox.Show("Нечего отменять", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Redo()
        {
            var doc = GetCurrentDocument();
            if (doc != null && _historyManager.CanRedo)
            {
                _isHistoryOperation = true;
                var state = _historyManager.Redo(doc);

                if (state != null)
                {
                    UpdateCanvasImage(doc, FindCanvasForDocument(doc));
                    UpdateStatusBar($"Повторено: {state.Description}");
                    UpdateUndoRedoButtons();
                }
                _isHistoryOperation = false;
            }
            else if (!_historyManager.CanRedo)
            {
                MessageBox.Show("Нечего повторять", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void UpdateUndoRedoButtons()
        {
            // Обновляем состояние кнопок в toolStrip
            foreach (ToolStripItem item in toolStrip.Items)
            {
                if (item is ToolStripButton button)
                {
                    if (button.Text.Contains("Отменить"))
                    {
                        button.Enabled = _historyManager.CanUndo;
                    }
                    else if (button.Text.Contains("Повторить"))
                    {
                        button.Enabled = _historyManager.CanRedo;
                    }
                }
            }
        }

        private void ResizeCanvas()
        {
            var doc = GetCurrentDocument();
            if (doc == null) return;

            using var dialog = new Form
            {
                Text = "Размер холста",
                Size = new Size(350, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var widthLabel = new Label { Text = "Ширина:", Location = new Point(10, 20), AutoSize = true };
            var widthNumeric = new NumericUpDown
            {
                Location = new Point(80, 20),
                Size = new Size(80, 20),
                Minimum = 1,
                Maximum = 5000,
                Value = doc.Width
            };

            var heightLabel = new Label { Text = "Высота:", Location = new Point(10, 50), AutoSize = true };
            var heightNumeric = new NumericUpDown
            {
                Location = new Point(80, 50),
                Size = new Size(80, 20),
                Minimum = 1,
                Maximum = 5000,
                Value = doc.Height
            };

            var preserveAspectCheck = new CheckBox
            {
                Text = "Сохранять пропорции",
                Location = new Point(10, 80),
                Checked = true
            };

            var okButton = new Button { Text = "OK", Location = new Point(80, 120), Size = new Size(80, 25) };
            var cancelButton = new Button { Text = "Отмена", Location = new Point(170, 120), Size = new Size(80, 25) };

            // Сохранение пропорций
            decimal aspectRatio = doc.Width / (decimal)doc.Height;

            // Создаем отдельные методы для обработчиков
            void WidthNumericValueChanged(object? sender, EventArgs e)
            {
                if (preserveAspectCheck.Checked)
                {
                    heightNumeric.ValueChanged -= HeightNumericValueChanged;
                    heightNumeric.Value = Math.Max(1, (int)(widthNumeric.Value / aspectRatio));
                    heightNumeric.ValueChanged += HeightNumericValueChanged;
                }
            }

            void HeightNumericValueChanged(object? sender, EventArgs e)
            {
                if (preserveAspectCheck.Checked)
                {
                    widthNumeric.ValueChanged -= WidthNumericValueChanged;
                    widthNumeric.Value = Math.Max(1, (int)(heightNumeric.Value * aspectRatio));
                    widthNumeric.ValueChanged += WidthNumericValueChanged;
                }
            }

            widthNumeric.ValueChanged += WidthNumericValueChanged;
            heightNumeric.ValueChanged += HeightNumericValueChanged;

            okButton.Click += (s, e) =>
            {
                int newWidth = (int)widthNumeric.Value;
                int newHeight = (int)heightNumeric.Value;

                if (newWidth != doc.Width || newHeight != doc.Height)
                {
                    // Сохраняем состояние в историю
                    _historyManager.PushState(doc, "Изменение размера холста");

                    _graphicEditorService.ResizeDocument(doc, newWidth, newHeight);

                    // Обновляем размер PictureBox
                    var canvas = FindCanvasForDocument(doc);
                    if (canvas != null)
                    {
                        canvas.Size = new Size(newWidth, newHeight);
                        UpdateCanvasImage(doc, canvas);
                    }

                    UpdateStatusBar($"Размер холста изменен: {newWidth} x {newHeight}");
                    UpdateUndoRedoButtons();
                }
                dialog.Close();
            };

            cancelButton.Click += (s, e) => dialog.Close();

            dialog.Controls.AddRange(new Control[] {
        widthLabel, widthNumeric, heightLabel, heightNumeric,
        preserveAspectCheck, okButton, cancelButton
    });

            dialog.ShowDialog();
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

        private void AddNewLayer()
        {
            var doc = GetCurrentDocument();
            if (doc != null)
            {
                using var dialog = new Form
                {
                    Text = "Новый слой",
                    Size = new Size(300, 150),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog
                };
                _historyManager.PushState(doc, "Добавление слоя");

                var nameLabel = new Label { Text = "Имя слоя:", Location = new Point(10, 20), AutoSize = true };
                var nameTextBox = new TextBox { Location = new Point(80, 20), Size = new Size(200, 20), Text = $"Слой {doc.Layers.Count + 1}" };

                var okButton = new Button { Text = "OK", Location = new Point(80, 60), Size = new Size(80, 25) };
                var cancelButton = new Button { Text = "Отмена", Location = new Point(170, 60), Size = new Size(80, 25) };

                okButton.Click += (s, e) =>
                {
                    var newLayer = _graphicEditorService.AddLayer(doc, nameTextBox.Text);
                    RefreshLayersList();
                    dialog.Close();
                };

                cancelButton.Click += (s, e) => dialog.Close();
                UpdateUndoRedoButtons();
                dialog.Controls.AddRange(new Control[] { nameLabel, nameTextBox, okButton, cancelButton });
                dialog.ShowDialog();
            }
        }

        private GraphicDocument? GetCurrentDocument()
        {
            var currentTab = documentsTabControl?.SelectedTab;
            return currentTab?.Tag as GraphicDocument;
        }

        private void RefreshLayersList()
        {
            var doc = GetCurrentDocument();
            if (doc != null && layersListBox != null)
            {
                layersListBox.Items.Clear();
                foreach (var layer in doc.Layers)
                {
                    layersListBox.Items.Add(layer.Name);
                }
                layersListBox.SelectedIndex = doc.ActiveLayerIndex;
                layersListBox.Invalidate();
            }
        }

        private void DeleteCurrentLayer()
        {
            var doc = GetCurrentDocument();
            if (doc != null && doc.Layers.Count > 1 && doc.ActiveLayerIndex >= 0)
            {
                var result = MessageBox.Show($"Удалить слой '{doc.Layers[doc.ActiveLayerIndex].Name}'?",
                    "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    _graphicEditorService.RemoveLayer(doc, doc.ActiveLayerIndex);
                    RefreshLayersList();
                    UpdateCanvasImage(doc, FindCanvasForDocument(doc));
                }
            }
            else if (doc != null && doc.Layers.Count <= 1)
            {
                MessageBox.Show("Нельзя удалить последний слой", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DuplicateCurrentLayer()
        {
            var doc = GetCurrentDocument();
            if (doc != null && doc.ActiveLayerIndex >= 0)
            {
                _graphicEditorService.DuplicateLayer(doc, doc.ActiveLayerIndex);
                RefreshLayersList();
                UpdateCanvasImage(doc, FindCanvasForDocument(doc));
            }
        }

        private void MergeCurrentLayer()
        {
            var doc = GetCurrentDocument();
            if (doc != null && doc.ActiveLayerIndex > 0) // Нельзя объединить слой 0
            {
                _graphicEditorService.MergeLayers(doc, doc.ActiveLayerIndex, doc.ActiveLayerIndex - 1);
                RefreshLayersList();
                UpdateCanvasImage(doc, FindCanvasForDocument(doc));
            }
        }

        private void MergeLayerDown()
        {
            var doc = GetCurrentDocument();
            if (doc != null && doc.ActiveLayerIndex < doc.Layers.Count - 1)
            {
                _graphicEditorService.MergeLayers(doc, doc.ActiveLayerIndex, doc.ActiveLayerIndex + 1);
                RefreshLayersList();
                UpdateCanvasImage(doc, FindCanvasForDocument(doc));
            }
        }

        private void MoveLayerUp()
        {
            var doc = GetCurrentDocument();
            if (doc != null)
            {
                _graphicEditorService.MoveLayerUp(doc, doc.ActiveLayerIndex);
                RefreshLayersList();
            }
        }


        private void MoveLayerDown()
        {
            var doc = GetCurrentDocument();
            if (doc != null)
            {
                _graphicEditorService.MoveLayerDown(doc, doc.ActiveLayerIndex);
                RefreshLayersList();
            }
        }

        private void RenameSelectedLayer()
        {
            var doc = GetCurrentDocument();
            if (doc != null && layersListBox.SelectedIndex >= 0)
            {
                var layer = doc.Layers[layersListBox.SelectedIndex];

                using var dialog = new Form
                {
                    Text = "Переименовать слой",
                    Size = new Size(300, 150),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog
                };

                var nameLabel = new Label { Text = "Имя слоя:", Location = new Point(10, 20), AutoSize = true };
                var nameTextBox = new TextBox { Location = new Point(80, 20), Size = new Size(200, 20), Text = layer.Name };

                var okButton = new Button { Text = "OK", Location = new Point(80, 60), Size = new Size(80, 25) };
                var cancelButton = new Button { Text = "Отмена", Location = new Point(170, 60), Size = new Size(80, 25) };

                okButton.Click += (s, e) =>
                {
                    layer.Name = nameTextBox.Text;
                    RefreshLayersList();
                    dialog.Close();
                };

                cancelButton.Click += (s, e) => dialog.Close();

                dialog.Controls.AddRange(new Control[] { nameLabel, nameTextBox, okButton, cancelButton });
                dialog.ShowDialog();
            }
        }

        private void UpdateTabTitle(GraphicDocument doc)
        {
            if (documentsTabControl?.SelectedTab != null && doc != null)
            {
                documentsTabControl.SelectedTab.Text = doc.DisplayName;
            }
        }
    }
}