using SoftCircuits.WinSettings;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ADriveMouseSimulatorForm.App
{
    public class AppSettings : XmlSettings, INotifyPropertyChanged
    {
        private static AppSettings? _instance;
        public static AppSettings Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AppSettings();
                    _instance.Load();
                }
                return _instance;
            }
        }

        private string _pathFolderPNG = Path.Combine(Application.StartupPath, "PaperTicket");

        public AppSettings() : base(nameof(AppSettings) + ".xml") { }

        public string PathFolderPNG
        {
            get => _pathFolderPNG;
            set
            {
                _pathFolderPNG = value;
                OnPropertyChanged(nameof(PathFolderPNG));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public object Clone() => this.MemberwiseClone();
    }
}
