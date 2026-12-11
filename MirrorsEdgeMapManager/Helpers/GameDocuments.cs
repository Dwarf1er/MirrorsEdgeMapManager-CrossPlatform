namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: the Documents folder that holds the game's configs, saves and published maps, for upstream's PathService.
    // On Windows it is the user's own. Elsewhere the game runs in a Wine prefix, such as Steam's Proton prefix,
    // which has its own Documents folder, found from the game folder that MainWindow passes in as the player selects it.
    internal static class GameDocuments
    {
        private static volatile string? _gameInstallPath;

        public static string? GameInstallPath
        {
            get => _gameInstallPath;
            set => _gameInstallPath = value;
        }

        // Without a prefix, the path is the user's own Documents folder, where the game's folder does not exist,
        // so upstream shows the Documents status as not found until a game folder inside a prefix is selected.
        public static string GetWineDocumentsPath() =>
            WinePrefix.Find(GameInstallPath)?.DocumentsPath
            ?? NonEmpty(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
            ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Documents");

        private static string? NonEmpty(string path) => string.IsNullOrEmpty(path) ? null : path;
    }
}
