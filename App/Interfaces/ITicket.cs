using ADriveMouseSimulatorForm.App.Models;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.Interfaces
{
    internal interface ITicket
    {
        public Func<FileInfo, bool> FilterGetTicket { get; set; } 
        public int GetNumberAnswers(FileInfo oFile) => oFile.NumberAnswer;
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

                TicketNumber = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[0]),
                NumberAnswer = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[1]),
                Theme = Convert.ToInt32((Path.GetFileName(x.Path).Split('_')[2]).Replace(".PNG", "", StringComparison.OrdinalIgnoreCase))
            }).Where(FilterGetTicket).ToList();
        }
    }
}
