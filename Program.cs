using ADriveMouseSimulatorForm.App.Services;

namespace ADriveMouseSimulatorForm
{
    internal static class Program
    {
        private static ADriveDB? _ADriveDB;
        public static ADriveDB ADriveDB => _ADriveDB ?? new ADriveDB("ADriveDB.db3");
        public static string GetPathApp() => Application.StartupPath.ToString();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            OnStart();
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }

        private static void OnStart()
        {
        }
    }
}