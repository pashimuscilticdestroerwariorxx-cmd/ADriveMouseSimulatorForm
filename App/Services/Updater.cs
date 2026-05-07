using Serilog;
using Updatum;

namespace ADriveMouseSimulatorForm.App.Services
{
    internal class Updater
    {
        internal static readonly UpdatumManager AppUpdater = new("pashimuscilticdestroerwariorxx-cmd", "ADriveMouseSimulatorForm")
        {
            AssetRegexPattern = $"^ADriveMouseSimulatorForm_{EntryApplication.GenericRuntimeIdentifier}_v",
            InstallUpdateWindowsExeType = UpdatumWindowsExeType.SingleFileApp,
        };

        public async void CheckForUpdates()
        {
            try
            {
                var updateFound = await AppUpdater.CheckForUpdatesAsync();

                if (!updateFound)
                {
                    Log.Information("Новая версия не найдена.");
                    return;
                }

                if (MessageBox.Show("Доступна новая версия приложения, обновить сейчас?", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;

                var downloadedAsset = await AppUpdater.DownloadUpdateAsync();

                if (downloadedAsset == null)
                    return;

                Log.Information("Обновление завершено...");
                await AppUpdater.InstallUpdateAsync(downloadedAsset);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка проверки версии - " + ex.Message ?? string.Empty);
            }
        }
    }
}
