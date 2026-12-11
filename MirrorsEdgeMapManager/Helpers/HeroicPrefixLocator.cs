using System.Text.Json;

namespace MirrorsEdgeMapManager.Helpers
{
    // Heroic installs a game in its own folder, such as ~/Games/Heroic/Mirrors Edge, and keeps its Wine prefix elsewhere,
    // so the prefix cannot be found from the game folder. Heroic records both: the game folder in its lists of
    // installed GOG and added games, and the prefix in the game's settings, GamesConfig/<app name>.json.
    internal static class HeroicPrefixLocator
    {
        public static string? FindPrefixPath(string gameDirectoryPath)
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            return FindPrefixPath(gameDirectoryPath, ConfigDirectories(Environment.GetEnvironmentVariable("XDG_CONFIG_HOME"), home), home);
        }

        internal static string? FindPrefixPath(string gameDirectoryPath, IEnumerable<string> configDirectories, string homeDirectory)
        {
            string? game = Normalize(gameDirectoryPath);
            if (game == null)
                return null;

            foreach (string config in configDirectories)
            {
                if (!Directory.Exists(config))
                    continue;

                string? appName = FindAppName(config, game);
                if (appName == null)
                    continue;

                if (ReadWinePrefix(Path.Combine(config, "GamesConfig", appName + ".json"), appName) is { } prefix)
                    return ExpandHome(prefix, homeDirectory);
            }
            return null;
        }

        // Heroic's own install, its Flatpak, and its macOS app.
        internal static IEnumerable<string> ConfigDirectories(string? xdgConfigHome, string homeDirectory) =>
        [
            Path.Combine(string.IsNullOrWhiteSpace(xdgConfigHome) ? Path.Combine(homeDirectory, ".config") : xdgConfigHome, "heroic"),
            Path.Combine(homeDirectory, ".var", "app", "com.heroicgameslauncher.hgl", "config", "heroic"),
            Path.Combine(homeDirectory, "Library", "Application Support", "heroic"),
        ];

        private static string? FindAppName(string config, string game)
        {
            // GOG games: {"installed": [{"appName": ..., "install_path": ...}]}
            using (JsonDocument? gog = ReadJson(Path.Combine(config, "gog_store", "installed.json")))
            {
                if (gog != null && gog.RootElement.ValueKind == JsonValueKind.Object
                    && gog.RootElement.TryGetProperty("installed", out JsonElement installed) && installed.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement entry in installed.EnumerateArray())
                    {
                        if (Normalize(GetString(entry, "install_path")) == game && GetString(entry, "appName") is { } appName)
                            return appName;
                    }
                }
            }

            // Games added to Heroic by hand: {"games": [{"app_name": ..., "install": {"executable": ...}}]}
            using (JsonDocument? sideload = ReadJson(Path.Combine(config, "sideload_apps", "library.json")))
            {
                if (sideload != null && sideload.RootElement.ValueKind == JsonValueKind.Object
                    && sideload.RootElement.TryGetProperty("games", out JsonElement games) && games.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement entry in games.EnumerateArray())
                    {
                        if (GetString(entry, "app_name") is not { } appName
                            || entry.ValueKind != JsonValueKind.Object
                            || !entry.TryGetProperty("install", out JsonElement install))
                        {
                            continue;
                        }

                        if (Normalize(GetString(install, "install_path")) == game
                            || Normalize(GetString(install, "executable")) is { } executable && executable.StartsWith(game + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                        {
                            return appName;
                        }
                    }
                }
            }

            return null;
        }

        // {"<app name>": {"winePrefix": ...}}
        private static string? ReadWinePrefix(string settingsFile, string appName)
        {
            using JsonDocument? settings = ReadJson(settingsFile);
            return settings != null && settings.RootElement.ValueKind == JsonValueKind.Object
                && settings.RootElement.TryGetProperty(appName, out JsonElement game)
                ? GetString(game, "winePrefix")
                : null;
        }

        private static JsonDocument? ReadJson(string file)
        {
            try
            {
                return File.Exists(file) ? JsonDocument.Parse(File.ReadAllText(file)) : null;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                return null;
            }
        }

        private static string? GetString(JsonElement element, string property) =>
            element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(property, out JsonElement value)
            && value.ValueKind == JsonValueKind.String
            && !string.IsNullOrWhiteSpace(value.GetString())
                ? value.GetString()
                : null;

        // Heroic can save the prefix with a leading ~.
        private static string ExpandHome(string path, string homeDirectory) =>
            path == "~" ? homeDirectory
            : path.StartsWith("~/", StringComparison.Ordinal) ? Path.Combine(homeDirectory, path[2..])
            : path;

        private static string? Normalize(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;
            try
            {
                return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path.Trim()));
            }
            catch (Exception ex) when (ex is ArgumentException or PathTooLongException or NotSupportedException)
            {
                return null;
            }
        }
    }
}
