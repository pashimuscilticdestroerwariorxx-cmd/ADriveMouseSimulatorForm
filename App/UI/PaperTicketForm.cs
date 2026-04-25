using ADriveMouseSimulatorForm.App.Models;
using ClosedXML.Excel;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using System.Data;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.UI
{
    public partial class PaperTicketForm : Form
    {
        private List<TicketPaper> _ticketPapers;
        private List<FileInfo> _fileInfoPapers;
        private List<FileInfo> _fileOrigInfoPapers;


        private int index = 0;
        public PaperTicketForm()
        {
            InitializeComponent();

            label1.Text = string.Empty;
            label2.Text = string.Empty;
            label3.Text = string.Empty;
            label4.Text = string.Empty;
            textBoxTheme.Text = "1";


            string filePath = Path.Combine(AppSettings.Instance.PathFolderPNG, "PaperTicket.xlsx");
            var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);
            _ticketPapers = worksheet.RowsUsed()
                .Take(56)
                .Select(row => new TicketPaper
                {
                    Id = row.Cell(1).GetValue<int>(),
                    ListValid = row.Cells(1, 11).Select(c => c.GetValue<int>()).ToList()
                }).ToList();


            _fileOrigInfoPapers = GetFindFiles(AppSettings.Instance.PathFolderPNG, new List<string>() { "**/*.png" });
            label1.Text = (_fileOrigInfoPapers.Count - 1).ToString();

            SetThemeFiles(1);
            GetTicket(true);
        }

        public List<FileInfo> GetFindFiles(string soursePath, List<string>? listFindType = null, List<string>? listFindLoop = null)
        {
            var matcher = new Matcher();

            if (listFindType is not null)
            {
                if (listFindType.Count == 0)
                    matcher.AddInclude("**/*.*");
                else
                    foreach (var file in listFindType)
                        matcher.AddInclude(file);
            }

            if (listFindLoop is not null)
                foreach (var file in listFindLoop)
                    matcher.AddExclude(file);


            var result = matcher.Execute(new DirectoryInfoWrapper(new DirectoryInfo(soursePath)));

            if (!result.HasMatches)
                return new List<FileInfo>();

            return result.Files.Select(x => new FileInfo()
            {
                FullPath = Path.Combine(soursePath, x.Path.Replace('/', '\\'))
                                                           ,
                Path = x.Path.Replace('/', '\\')
                                                           ,
                Name = Path.GetFileName(x.Path)
                                                           ,
                Type = Path.GetExtension(x.Path),

                TickeNumber = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[0]),
                QuestionNumber = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[1]),
                Theme = Convert.ToInt32((Path.GetFileName(x.Path).Split('_')[2]).Replace(".PNG", "", StringComparison.OrdinalIgnoreCase))
            }).ToList();
        }


        public void SetThemeFiles(int theme)
        {
            _fileInfoPapers = _fileOrigInfoPapers.Where(x => x.Theme == theme).ToList();
            label1.Text = (_fileInfoPapers.Count - 1).ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        public void GetTicket(bool isNext)
        {
            if (isNext)
                index++;
            else
                index--;

            if (index >= _fileInfoPapers.Count)
                index = 1;

            if (index == 0)
                index = 1;

            if (_fileInfoPapers.Count() == 0)
               return;

            label2.Text = index.ToString();


            var oFile = _fileInfoPapers[index];
            label4.Text = "Тема: " + oFile.Theme.ToString() + Environment.NewLine
                        + "Билет: " + oFile.TickeNumber.ToString() + Environment.NewLine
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
                MessageBox.Show($"Не удалось загрузить изображение:\n{ex.Message}",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            label3.Text = string.Empty;
            label3.ForeColor = Color.Black;
            textBox1.Text = string.Empty;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            GetTicket(true);
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
                return;

            var inputAnswer = Convert.ToInt32(textBox1.Text);

            if (inputAnswer == 0)
                return;

            var oFile = _fileInfoPapers[index];
            var oTicket = _ticketPapers.FirstOrDefault(x => x.Id == oFile.TickeNumber);
            var correctAnswer = oTicket?.ListValid[oFile.QuestionNumber];

            label3.Text = correctAnswer.ToString();

            if (inputAnswer == correctAnswer)
                label3.ForeColor = Color.Green;
            else
                label3.ForeColor = Color.Red;
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b')
                e.Handled = true;

            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                button2_Click(null, EventArgs.Empty);
                button1.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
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
                index = 0;
                label2.Text = string.Empty;
                label3.Text = string.Empty;
                label4.Text = string.Empty;
            }
        }
    }
}
