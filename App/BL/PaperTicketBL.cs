using ADriveMouseSimulatorForm.App.Interfaces;
using ClosedXML.Excel;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using System.ComponentModel;
using FileInfo = ADriveMouseSimulatorForm.App.Models.FileInfo;

namespace ADriveMouseSimulatorForm.App.BL
{
    public class TicketAnswers
    {
        [DisplayName("Ид")]
        [Browsable(false)]
        public int Id { get; set; }
        public List<int> ListValid { get; set; }
    }

    public class PaperTicketBL: ITicket
    {
        private List<TicketAnswers> _listAnswers;
        public Func<FileInfo, bool> FilterGetTicket { get; set; }

        public PaperTicketBL() 
        {
            _listAnswers = GetAnswers();
            FilterGetTicket = x => x.TicketNumber < 100;
        }

        public List<TicketAnswers> GetAnswers()
        {
            string filePath = Path.Combine(AppSettings.Instance.PathFolderPNG, "PaperTicket.xlsx");
            var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);
            return worksheet.RowsUsed()
                .Take(56)
                .Select(row => new TicketAnswers
                {
                    Id = row.Cell(1).GetValue<int>(),
                    ListValid = row.Cells(1, 11).Select(c => c.GetValue<int>()).ToList()
                }).ToList();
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

                TicketNumber = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[0]),
                QuestionNumber = Convert.ToInt32(Path.GetFileName(x.Path).Split('_')[1]),
                Theme = Convert.ToInt32((Path.GetFileName(x.Path).Split('_')[2]).Replace(".PNG", "", StringComparison.OrdinalIgnoreCase))
            }).Where(FilterGetTicket).ToList();
        }

        public int GetNumberAnswers(FileInfo oFile)
        {
            var oTicket = _listAnswers.FirstOrDefault(x => x.Id == oFile.TicketNumber);
            return (int)(oTicket?.ListValid[oFile.QuestionNumber]);
        }
    }
}
