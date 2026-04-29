using ADriveMouseSimulatorForm.App.Models;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.Interfaces
{
    internal interface ITicket
    {
        public List<FileInfo> GetFindFiles(string soursePath, List<string>? listFindType = null, List<string>? listFindLoop = null);
        public int GetNumberAnswers(FileInfo oFile);
    }
}
