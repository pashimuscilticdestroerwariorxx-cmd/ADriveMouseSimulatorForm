using ADriveMouseSimulatorForm.App.Interfaces;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.BL
{
    internal class NoviPovorotTicketBL :ITicket
    {
        public Func<FileInfo, bool> FilterGetTicket { get; set; }

        public NoviPovorotTicketBL()
        {
            FilterGetTicket = x => x.TicketNumber >= 800 && x.TicketNumber <= 1200;
        }
    }
}
