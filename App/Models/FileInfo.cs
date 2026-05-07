namespace ADriveMouseSimulatorForm.App.Models
{
    public class FileInfo
    {
        public string FullPath { get; set; }
        public string Path { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

        public int TicketNumber { get; set; } = 0;
        public int Theme { get; set; } = 0;
        public int QuestionNumber { get; set; } = 0;
        public int NumberAnswer { get; set; } = 0;
    }
}
