using System;
using System.Windows.Forms;

namespace Timecon.Modules.TextEditor
{
    public partial class FindReplaceForm : Form
    {

        public event Action<string, bool, bool, bool> FindClicked;
        public event Action<string, string, bool, bool> ReplaceAllClicked;
        public event Action<string, string, bool, bool> ReplaceClicked;

        public event Action SearchClosed;
        private Button findNextButton;
        private TextBox findTextBox, replaceTextBox;
        private CheckBox matchCaseCheckBox, wholeWordCheckBox;
        private Button findButton, replaceButton, replaceAllButton;

        public FindReplaceForm(bool showReplace)
        {
            InitializeComponent(showReplace);
        }

        private void InitializeComponent(bool showReplace)
        {
            this.Size = new Size(400, showReplace ? 230 : 180);
            this.Text = showReplace ? "Найти и заменить" : "Найти";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            var findLabel = new Label { Text = "Найти:", Location = new Point(10, 15), AutoSize = true };
            findTextBox = new TextBox { Location = new Point(80, 12), Size = new Size(250, 20) };

            matchCaseCheckBox = new CheckBox { Text = "Учитывать регистр", Location = new Point(80, 40), AutoSize = true };
            wholeWordCheckBox = new CheckBox { Text = "Слово целиком", Location = new Point(220, 40), AutoSize = true };

            // Кнопки для обычного поиска
            if (!showReplace)
            {
                findButton = new Button { Text = "Найти", Location = new Point(80, 70), Size = new Size(80, 25) };
                findNextButton = new Button { Text = "Следующее", Location = new Point(165, 70), Size = new Size(80, 25) };
                var cancelButton = new Button { Text = "Отмена", Location = new Point(250, 70), Size = new Size(80, 25) };

                findButton.Click += (s, e) => FindClicked?.Invoke(findTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked, false);
                findNextButton.Click += (s, e) => FindClicked?.Invoke(findTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked, true);
                cancelButton.Click += (s, e) => this.Close();

                this.Controls.AddRange(new Control[] {
            findLabel, findTextBox, matchCaseCheckBox, wholeWordCheckBox,
            findButton, findNextButton, cancelButton
        });
            }
            else
            {
                // Кнопки для поиска и замены
                var replaceLabel = new Label { Text = "Заменить на:", Location = new Point(10, 105), AutoSize = true };
                replaceTextBox = new TextBox { Location = new Point(80, 102), Size = new Size(250, 20) };

                findButton = new Button { Text = "Найти", Location = new Point(80, 70), Size = new Size(80, 25) };
                findNextButton = new Button { Text = "Следующее", Location = new Point(165, 70), Size = new Size(80, 25) }; 
                replaceButton = new Button { Text = "Заменить", Location = new Point(80, 160), Size = new Size(80, 25) };
                replaceAllButton = new Button { Text = "Все", Location = new Point(165, 160), Size = new Size(80, 25) };
                var cancelButton = new Button { Text = "Отмена", Location = new Point(250, 70), Size = new Size(80, 25) };

                findButton.Click += (s, e) => FindClicked?.Invoke(findTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked, false);
                findNextButton.Click += (s, e) => FindClicked?.Invoke(findTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked, true);
                replaceButton.Click += (s, e) => ReplaceClicked?.Invoke(findTextBox.Text, replaceTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked);
                replaceAllButton.Click += (s, e) => ReplaceAllClicked?.Invoke(findTextBox.Text, replaceTextBox.Text, matchCaseCheckBox.Checked, wholeWordCheckBox.Checked);
                cancelButton.Click += (s, e) => this.Close();

                this.Controls.AddRange(new Control[] {
            findLabel, findTextBox, matchCaseCheckBox, wholeWordCheckBox,
            replaceLabel, replaceTextBox,
            findButton, findNextButton, replaceButton, replaceAllButton, cancelButton
        });
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SearchClosed?.Invoke();
            base.OnFormClosed(e);
        }

        private void ReplaceAll()
        {
            if (ReplaceAllClicked != null)
            {
                ReplaceAllClicked?.Invoke(findTextBox.Text, replaceTextBox.Text,
                    matchCaseCheckBox.Checked, wholeWordCheckBox.Checked);
            }
        }

    }
}