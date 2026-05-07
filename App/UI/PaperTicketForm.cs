using ADriveMouseSimulatorForm.App.BL;
using ADriveMouseSimulatorForm.App.Interfaces;
using System.Diagnostics;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.UI
{
    public partial class PaperTicketForm : Form
    {
        private List<FileInfo> _themeFileTicket;
        private List<FileInfo> _allFileTicket;
        private ITicket _ticket { get; set; }
        private int _index = 0;
        private int _stateAnswer { get; set; } = 0;

        public PaperTicketForm()
        {
            InitializeComponent();
            this.KeyPreview = true;

            comboBoxTreningType.Items.AddRange(new string[] { "Бумажные билеты", "ADrive", "Новый поворот"});
            comboBoxTreningType.SelectedIndex = 0;
            comboBoxTreningType.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public void SetTrening()
        {
            //labelCountTicket.Text = string.Empty;
            textBoxTheme.Text = "1";

            _allFileTicket = _ticket.GetFindFiles(AppSettings.Instance.PathFolderPNG, new List<string>() { "**/*.png" });
            //labelCountTicket.Text = (_allFileTicket.Count - 1).ToString();

            SetThemeFiles(1);
        }

        public void SetThemeFiles(int theme)
        {
            if (theme == 0)
                _themeFileTicket = _allFileTicket.ToList();
            else
                _themeFileTicket = _allFileTicket.Where(x => x.Theme == theme).ToList();

            labelCounterTicket.Tag = (_themeFileTicket.Count - 1).ToString();
            _index = 0;

            if (_themeFileTicket.Count == 0)
            {
                labelCounterTicket.Text = "0";
                pictureBox1.Image = null;
            }

            //labelCounterTicket.Text = string.Empty;
            labelAnswer.Text = string.Empty;
            labelInfoTicket.Text = string.Empty;
            GetTicket(true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        public void GetTicket(bool isNext)
        {
            if (isNext)
                _index++;
            else
                _index--;

            if (_index == 0 || _index == -1 || _index >= _themeFileTicket.Count)
                _index = 1;

            if (_themeFileTicket.Count() == 0)
                return;

            labelCounterTicket.Text = $"{labelCounterTicket.Tag}/{_index.ToString()}";

            var oFile = _themeFileTicket[_index];
            labelInfoTicket.Text = "Тема: " + oFile.Theme.ToString() + Environment.NewLine
                        + "Билет: " + oFile.TicketNumber.ToString() + Environment.NewLine
                        + "Вопрос: " + oFile.QuestionNumber.ToString();

            try
            {
                using (var tempImage = Image.FromFile(oFile.FullPath))
                {
                    pictureBox1.Image = new Bitmap(tempImage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить изображение:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            labelAnswer.Text = string.Empty;
            textBox1.Text = string.Empty;

            _stateAnswer = 0;
            labelAnswer.ForeColor = GetColor();
            pictureBox1.Invalidate();
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            GetTicket(true);
            textBox1.Focus();
        }

        private void buttonAnswer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return;

            var inputAnswer = Convert.ToInt32(textBox1.Text);

            if (inputAnswer == 0)
                return;

            var correctAnswer = _ticket.GetNumberAnswers(_themeFileTicket[_index]);

            labelAnswer.Text = correctAnswer.ToString();

            if (inputAnswer == correctAnswer)
                _stateAnswer = 1;
            else
                _stateAnswer = -1;

            labelAnswer.ForeColor = GetColor();

            pictureBox1.Invalidate();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                e.Handled = true;

            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                buttonAnswer_Click(null, EventArgs.Empty);
                buttonNext.Focus();
            }
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            GetTicket(false);
            textBox1.Focus();
        }

        private void textBoxTheme_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                e.Handled = true;

            if (e.KeyChar == (char)Keys.Enter)
            {
                SetThemeFiles(Convert.ToInt32(textBoxTheme.Text));
                textBox1.Focus();
            }
        }

        private void comboBoxTreningType_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Normal;

            switch (comboBoxTreningType?.SelectedItem?.ToString())
            {
                case "Бумажные билеты":
                    _ticket = new PaperTicketBL();
                    break;
                case "ADrive":
                    _ticket = new ADriveTicketBL();
                    break;
                case "Новый поворот":
                    _ticket = new NoviPovorotTicketBL();
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    break;
            }
            SetTrening();
            textBoxTheme.Focus();
        }

        private Color GetColor()
        {
            Color borderColor = this.BackColor;
            switch (_stateAnswer)
            {
                case -1:
                    borderColor = Color.Red;
                    break;
                case 1:
                    borderColor = Color.Green;
                    break;
            }
            return borderColor;
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(GetColor(), 10))
            {
                Rectangle rect = new Rectangle(0, 0, pictureBox1.Width - 1, pictureBox1.Height - 1);
                e.Graphics.DrawRectangle(pen, rect);
            }
        }

        private void buttonOpenFolder_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(AppSettings.Instance.PathFolderPNG))
                Process.Start("explorer.exe", AppSettings.Instance.PathFolderPNG);
        }

        private void PaperTicketForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                this.Close();

            if (e.KeyCode == Keys.Right)
                buttonNext_Click(null, EventArgs.Empty);

            if (e.KeyCode == Keys.Left)
                buttonPrevious_Click(null, EventArgs.Empty);
        }
    }
}
