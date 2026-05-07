using ADriveMouseSimulatorForm.App.Interfaces;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.BL
{
    internal class ADriveTicketBL : ITicket
    {
        public Func<FileInfo, bool> FilterGetTicket { get; set; }

        public ADriveTicketBL()
        {
            FilterGetTicket = x => x.TicketNumber >= 100 && x.TicketNumber <= 799;
        }
    }
}
