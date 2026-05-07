using ADriveMouseSimulatorForm.App;
using ADriveMouseSimulatorForm.App.BL;
using ADriveMouseSimulatorForm.App.Models;
using ADriveMouseSimulatorForm.App.UI;
using NHotkey;
using NHotkey.WindowsForms;
using Updatum;

namespace ADriveMouseSimulatorForm
{
    public partial class Form1 : Form
    {
        private static TicketBL TicketBL;
        private int _totalTicket { get; set; } = 0;
        private Ticket lastTicket { get; set; }
        public Form1()
        {
            InitializeComponent();
            this.textBox3.Text = "1";
            this.label1.Text = "";
            this.labelTotalTicket.Text = "";

            TicketBL = new TicketBL();
            HotkeyManager.Current.AddOrReplace("MyHotkey", Keys.Control | Keys.R, OnHotkeyPressed);
            //HotkeyManager.Current.AddOrReplace("MyHotkeySpecTicket", Keys.Control | Keys.S, OnHotkeyAddSpecTicket);
        }

        private void OnHotkeyAddSpecTicket(object? sender, HotkeyEventArgs e)
        {
            if (lastTicket is null)
                return;

            Program.ADriveDB.InsertAsync<Ticket>(lastTicket);
        }

        private void OnHotkeyPressed(object? sender, HotkeyEventArgs e)
        {
            var mouseArgs = new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0);
            this.buttonTicket_MouseUp(null, mouseArgs);
            e.Handled = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MouseSimulator.GetCursorPos(out Point currentPos);
            this.label1.Text = ($"Текущая позиция: ({currentPos.X}, {currentPos.Y})");
        }
        private List<int> GetListThemes(int inputThemeNumber)
        {
            if (this.checkSaveTicket.Checked)
                return TicketBL.GetListSaveThemes(inputThemeNumber, this.checkRandTheme.Checked);

            if (this.checkRandTheme.Checked)
                return TicketBL.GetListThemes(inputThemeNumber);

            return new List<int>();
        }

        private List<int> GetListTicket(int inputThemeNumber)
        {
            if (this.checkSaveTicket.Checked)
                return TicketBL.GetSaveListTicket(inputThemeNumber);

            if (this.checkRandTheme.Checked)
                return TicketBL.GetListTicket(inputThemeNumber);

            return TicketBL.GetListTicket(inputThemeNumber);
        }


        private void buttonTicket_MouseUp(object sender, MouseEventArgs e)
        {
            int inputThemeNumber = Convert.ToInt32(this.textBox3.Text);
            var listThemes = GetListThemes(inputThemeNumber);

            if (listThemes.Count != 0)
            {
                inputThemeNumber = TicketBL.GetRandThemeNumber(listThemes);
                var resultThemesXY = TicketBL.GetThemesXY(inputThemeNumber);

                MouseSimulator.MoveAndClick(resultThemesXY.x, resultThemesXY.y);
                Thread.Sleep(300);
            }

            var listTicket = GetListTicket(inputThemeNumber);

            int ticketNumber = TicketBL.GetRandTicket(listTicket, inputThemeNumber);

            if (ticketNumber == 0)
                return;

            var resultXY = TicketBL.GetTicketXY(ticketNumber);

            lastTicket = new Ticket(inputThemeNumber, ticketNumber);

            if (e.Button == MouseButtons.Left)
                MouseSimulator.MoveClickAndEnter(resultXY.x, resultXY.y);
            else
                MouseSimulator.Move(resultXY.x, resultXY.y);

            MouseSimulator.GetCursorPos(out Point currentPos);

            string message = $"Выбрана тема {inputThemeNumber}, билет №{ticketNumber}"
                           + Environment.NewLine;
            this.label1.Text = message;

            this.richTextBox1.AppendText($"Выбрана тема {inputThemeNumber}, билет №{ticketNumber}" + Environment.NewLine);

            if (e.Button == MouseButtons.Left)
                MouseSimulator.Move(900, 800);

            _totalTicket++;
            this.labelTotalTicket.Text = $"Количество билетов - {_totalTicket.ToString()}";
        }

        private void buttonClearList_Click(object sender, EventArgs e)
        {
            this.richTextBox1.Text = string.Empty;
            TicketBL.CounterTicket = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new PaperTicketForm().ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppSettings.Instance.Save();
        }

        internal static readonly UpdatumManager AppUpdater = new("sn4k3", "UVtools")
        {
            InstallUpdateWindowsInstallerArguments = "/qb" // Displays a basic user interface for MSI package
        };

        private async void Form1_Load(object sender, EventArgs e)
        {

            //try
            //{
            //    // Check for updates
            //    // Return true if a new version is available, otherwise false
            //    var updateFound = await AppUpdater.CheckForUpdatesAsync();

            //    // Stop if no update is found
            //    if (!updateFound) return;

            //    // Optional show a message to the user with the changelog
            //    Console.WriteLine("Changelog:");
            //    Console.WriteLine(AppUpdater.GetChangelog());

            //    // Downloads the update to temporary folder.
            //    // Returns a UpdatumDownloadAsset object with the download information
            //    // Returns null if failed to download the asset
            //    var downloadedAsset = await AppUpdater.DownloadUpdateAsync();

            //    if (downloadedAsset == null)
            //    {
            //        Console.WriteLine("Failed to download the update.");
            //        return;
            //    }

            //    // You can manually handle the installation or call the Install method:
            //    // Returns false if the installation failed ortherwise it will never return true as the process will be terminated to complete the installation.
            //    await AppUpdater.InstallUpdateAsync(downloadedAsset);
            //}
            //catch (Exception ex)
            //{
            //    // Handle exceptions
            //    Console.WriteLine($"Error: {ex.Message}");
            //}




            //var githubUpdater = new Updater("YourGitHubUsername", "YourRepoName");

            //// Проверяем наличие обновлений
            //if (await githubUpdater.CheckForUpdatesAsync())
            //{
            //    // Загружаем и запускаем установщик (обычно .exe или .msi файл из релиза)
            //    githubUpdater.DownloadAndInstallUpdate();
            //}
        }

        private void labelTotalTicket_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
