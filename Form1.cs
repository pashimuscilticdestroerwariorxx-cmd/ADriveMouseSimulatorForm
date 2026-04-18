using ADriveMouseSimulatorForm.BL;
using static System.Windows.Forms.AxHost;

namespace ADriveMouseSimulatorForm
{
    public partial class Form1 : Form
    {
        private static TicketBL TicketBL;

        public Form1()
        {
            InitializeComponent();
            this.textBox1.Text = "1";
            this.textBox2.Text = "1";
            this.textBox3.Text = "1";

            TicketBL = new TicketBL();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MouseSimulator.MoveAndClick(Convert.ToInt32(this.textBox1.Text), Convert.ToInt32(this.textBox2.Text));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MouseSimulator.MoveClickAndEnter(Convert.ToInt32(this.textBox1.Text), Convert.ToInt32(this.textBox2.Text));
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MouseSimulator.MoveAndClick3(Convert.ToInt32(this.textBox1.Text), Convert.ToInt32(this.textBox2.Text));
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MouseSimulator.GetCursorPos(out Point currentPos);
            this.label1.Text = ($"Текущая позиция: ({currentPos.X}, {currentPos.Y})");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // int inputThemeNumber = Convert.ToInt32(this.textBox3.Text);
            //Theme selectedTheme = themes[inputThemeNumber - 1];
            //int ticketCount = selectedTheme.TicketCount;

            //// Генерация случайного номера билета
            //Random rand = new Random();
            ////int ticketNumber = rand.Next(1, ticketCount + 1);
            //int ticketNumber = GetRandomTicket(ticketCount, inputThemeNumber);


            //// Вычисление координат
            //int row = (ticketNumber - 1) / TicketsPerRow;


            //int col = (ticketNumber - 1) % TicketsPerRow;
            //int x = StartX + col * StepX;

            //int y = StartY + row * StepY;

            //MouseSimulator.GetCursorPos(out Point currentPos);

            //string message = $"Выбрана тема {inputThemeNumber}, билет №{ticketNumber}"
            //                + Environment.NewLine
            //                + $"Текущая позиция: ({currentPos.X}, {currentPos.Y})";

            //this.label1.Text = message;

            //MouseSimulator.MoveAndClick3(x, y);
             var f = TicketBL.GetTicketNumberFromRange(1,2);
        }



        private void button6_Click(object sender, EventArgs e)
        {
            int inputThemeNumber = Convert.ToInt32(this.textBox3.Text);

            int ticketNumber = TicketBL.GetTicketNumber(inputThemeNumber);
            var resultXY = TicketBL.GetXY(ticketNumber);

            MouseSimulator.MoveClickAndEnter(resultXY.x, resultXY.y);

            MouseSimulator.GetCursorPos(out Point currentPos);

            string message = $"Выбрана тема {inputThemeNumber}, билет №{ticketNumber}"
                           + Environment.NewLine
                           + $"Текущая позиция: ({currentPos.X}, {currentPos.Y})";
            this.label1.Text = message;
        }
    }
}
