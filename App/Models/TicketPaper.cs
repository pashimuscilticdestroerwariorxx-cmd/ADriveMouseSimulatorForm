using System.ComponentModel;

namespace ADriveMouseSimulatorForm.App.Models
{
    public class TicketPaper
    {
        [DisplayName("Ид")]
        [Browsable(false)]
        public int Id { get; set; }

        //public int Number { get; set; } = 0;

        public List<int> ListValid { get; set; }
    }
}
