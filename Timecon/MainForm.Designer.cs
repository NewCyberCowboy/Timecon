namespace Timecon
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip;
        private ToolStripMenuItem applicationsToolStripMenuItem;
        private ToolStrip toolStrip;
        private ToolStripButton settingsToolStripButton;
        private ToolStripButton helpToolStripButton;
        private ToolStripButton aboutToolStripButton;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private Panel contentPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Text = "Timecon - Интегрированный пакет приложений";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Главное меню
            this.menuStrip = new MenuStrip();
            this.applicationsToolStripMenuItem = new ToolStripMenuItem("Приложения");
            this.menuStrip.Items.Add(this.applicationsToolStripMenuItem);

            // Панель инструментов
            this.toolStrip = new ToolStrip();
            this.settingsToolStripButton = new ToolStripButton("Настройки");
            this.helpToolStripButton = new ToolStripButton("Справка");
            this.aboutToolStripButton = new ToolStripButton("О программе");

            this.toolStrip.Items.AddRange(new ToolStripItem[] {
                this.settingsToolStripButton,
                new ToolStripSeparator(),
                this.helpToolStripButton,
                this.aboutToolStripButton
            });

            // Строка статуса
            this.statusStrip = new StatusStrip();
            this.statusLabel = new ToolStripStatusLabel("Готов");
            this.statusStrip.Items.Add(this.statusLabel);

            // Панель контента
            this.contentPanel = new Panel();
            this.contentPanel.Dock = DockStyle.Fill;

            // Компоновка формы
            this.Controls.AddRange(new Control[] {
                this.contentPanel,
                this.statusStrip,
                this.toolStrip,
                this.menuStrip
            });

            this.MainMenuStrip = this.menuStrip;

            // Настройка внешнего вида
            this.settingsToolStripButton.Click += settingsToolStripButton_Click;
            this.helpToolStripButton.Click += helpToolStripButton_Click;
            this.aboutToolStripButton.Click += aboutToolStripButton_Click;
        }
    }
}