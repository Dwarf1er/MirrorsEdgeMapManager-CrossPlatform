using MirrorsEdgeMapManager.Services;

namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: on the first launch outside Windows, saves the folder of a Steam copy of the game, so it needs no folder selection.
    // Upstream's view model then loads and checks it as if the player had selected it.
    internal static class SteamGameFolder
    {
        public static void SaveIfUnset(ConfigurationService configService)
        {
            if (OperatingSystem.IsWindows())
                return;

            var config = configService.LoadConfiguration();
            if (!string.IsNullOrWhiteSpace(config.GameInstallPath))
                return;

            string? gameDirectory = SteamLibraryLocator.FindGameDirectory(SteamLibraryLocator.GetSteamRoots(
                windowsInstallPath: null,
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)));
            if (gameDirectory == null || !new PathService().ValidateGameInstallPath(gameDirectory))
                return;

            config.GameInstallPath = gameDirectory;
            configService.SaveConfiguration(config);
        }
    }
}
