using ADriveMouseSimulatorForm.App.Services;
using Serilog;
using Updatum;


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
            Log.Logger = new LoggerConfiguration()
                        .MinimumLevel.Debug() // Записываем все логи от уровня Debug и выше
                        .WriteTo.Debug() // Вывод в окно Output Visual Studio (для отладки)
                        .WriteTo.File(@"logs\log.txt", rollingInterval: RollingInterval.Day) // Логи в файл
                        .WriteTo.SQLite(@"logs\app.db") // Пример для Raycoon.Serilog.Sinks.SQLite и SQLiteSink
                        .CreateLogger();

            Application.ThreadException += (sender, e) =>
            {
                Log.Error(e.Exception, e?.Exception.Message ?? string.Empty);
                MessageBox.Show("Произошла ошибка. Приложение продолжит работу.");
            };

            Log.Information("Приложение запускается...");

            new Updater().CheckForUpdates();
        }

 


    }
}