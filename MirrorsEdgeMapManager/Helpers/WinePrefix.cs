namespace MirrorsEdgeMapManager.Helpers
{
    // A Wine prefix that Mirror's Edge runs in outside Windows: Steam's Proton prefix, or any prefix
    // whose drive_c holds the game, such as the ones Lutris, Heroic, Bottles, CrossOver and Whisky create.
    internal sealed class WinePrefix
    {
        // Mirror's Edge's Steam app ID, which names its Proton prefix under steamapps/compatdata.
        internal const string SteamAppId = "17410";

        // Proton runs every game as this Windows user.
        internal const string ProtonUserName = "steamuser";

        // The game keeps its configs, saves and published maps under Documents/EA Games/Mirror's Edge.
        private static readonly string[] GameDocumentsParts = { "EA Games", "Mirror's Edge" };

        // The folder that holds drive_c and the registry files.
        public string Path { get; }

        // The Windows user the game runs as, whose Documents folder holds the game's configs.
        public string UserName { get; }

        public string DriveC => System.IO.Path.Combine(Path, "drive_c");

        public string DocumentsPath => System.IO.Path.Combine(DriveC, "users", UserName, "Documents");

        // Steam's Proton prefix, which only Steam should start.
        public bool IsProton { get; }

        private WinePrefix(string path, string userName, bool isProton = false)
        {
            Path = path;
            UserName = userName;
            IsProton = isProton;
        }

        // The prefix the game runs in: the one set in memm-wine.ini, else the one found from the game folder,
        // else the one Heroic set up for it. Returns null when none of them has one.
        public static WinePrefix? ForGame(string? gameDirectoryPath) =>
            ForGame(gameDirectoryPath, WinePrefixSetting.Read(), HeroicPrefixLocator.FindPrefixPath);

        internal static WinePrefix? ForGame(string? gameDirectoryPath, string? prefixSetting, Func<string, string?> findHeroicPrefix) =>
            AtPath(prefixSetting)
            ?? Find(gameDirectoryPath)
            ?? (string.IsNullOrWhiteSpace(gameDirectoryPath) ? null : AtPath(findHeroicPrefix(gameDirectoryPath)));

        // The prefix in a folder, such as one set by hand or in Heroic's settings. A Proton prefix folder, such as Heroic makes
        // for Proton or Steam's compatdata/17410, holds the Wine prefix in pfx. Returns null when the folder has no drive_c.
        public static WinePrefix? AtPath(string? prefixPath)
        {
            if (string.IsNullOrWhiteSpace(prefixPath))
                return null;

            string path;
            try
            {
                path = System.IO.Path.TrimEndingDirectorySeparator(System.IO.Path.GetFullPath(prefixPath.Trim()));
            }
            catch (Exception ex) when (ex is ArgumentException or PathTooLongException or NotSupportedException)
            {
                return null;
            }

            string pfx = System.IO.Path.Combine(path, "pfx");
            if (Directory.Exists(System.IO.Path.Combine(pfx, "drive_c")))
                path = pfx;

            string driveC = System.IO.Path.Combine(path, "drive_c");
            if (!Directory.Exists(driveC))
                return null;

            string normalized = path.Replace('\\', '/');
            bool isSteamProton = normalized.EndsWith($"/steamapps/compatdata/{SteamAppId}/pfx", StringComparison.OrdinalIgnoreCase);
            return new WinePrefix(path, ChooseUserName(driveC), isSteamProton);
        }

        // Returns null when the game is not in a Steam library with a Proton prefix, nor inside a prefix's drive_c.
        public static WinePrefix? Find(string? gameDirectoryPath)
        {
            if (string.IsNullOrWhiteSpace(gameDirectoryPath))
                return null;

            DirectoryInfo game;
            try
            {
                game = new DirectoryInfo(System.IO.Path.TrimEndingDirectorySeparator(gameDirectoryPath.Trim()));
            }
            catch (Exception ex) when (ex is ArgumentException or PathTooLongException or NotSupportedException)
            {
                return null;
            }

            return FindProtonPrefix(game) ?? FindEnclosingPrefix(game);
        }

        // Steam installs the game in <library>/steamapps/common/<folder> and keeps its prefix in <library>/steamapps/compatdata.
        private static WinePrefix? FindProtonPrefix(DirectoryInfo game)
        {
            DirectoryInfo? common = game.Parent;
            DirectoryInfo? steamApps = common?.Parent;
            if (common == null || steamApps == null
                || !common.Name.Equals("common", StringComparison.OrdinalIgnoreCase)
                || !steamApps.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string prefix = System.IO.Path.Combine(steamApps.FullName, "compatdata", SteamAppId, "pfx");
            return Directory.Exists(prefix) ? new WinePrefix(prefix, ProtonUserName, isProton: true) : null;
        }

        // A game installed inside a prefix, including a Steam client that itself runs in the prefix.
        private static WinePrefix? FindEnclosingPrefix(DirectoryInfo game)
        {
            for (DirectoryInfo? current = game; current?.Parent != null; current = current.Parent)
            {
                if (!current.Name.Equals("drive_c", StringComparison.OrdinalIgnoreCase))
                    continue;

                string prefix = current.Parent.FullName;
                if (!File.Exists(System.IO.Path.Combine(prefix, "system.reg")))
                    return null;

                return new WinePrefix(prefix, ChooseUserName(current.FullName));
            }
            return null;
        }

        // Prefers the user whose Documents already hold the game's folder.
        // Wine names the user after the account that created the prefix, and CrossOver names it crossover.
        private static string ChooseUserName(string driveC)
        {
            string usersDirectory = System.IO.Path.Combine(driveC, "users");
            List<string> users = Directory.Exists(usersDirectory)
                ? Directory.EnumerateDirectories(usersDirectory)
                    .Select(System.IO.Path.GetFileName)
                    .OfType<string>()
                    .Where(name => !name.Equals("Public", StringComparison.OrdinalIgnoreCase))
                    .Order(StringComparer.Ordinal)
                    .ToList()
                : new List<string>();

            string? withGameFolder = users.FirstOrDefault(user =>
                Directory.Exists(System.IO.Path.Combine([usersDirectory, user, "Documents", .. GameDocumentsParts])));

            return withGameFolder
                ?? users.FirstOrDefault(user => user.Equals(Environment.UserName, StringComparison.Ordinal))
                ?? users.FirstOrDefault()
                ?? Environment.UserName;
        }
    }
}
