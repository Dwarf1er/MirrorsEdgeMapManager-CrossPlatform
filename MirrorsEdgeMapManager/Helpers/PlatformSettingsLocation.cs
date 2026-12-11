namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: where upstream's ConfigurationService keeps memm.ini.
    // The file sits next to the executable, as upstream keeps it, so the app stays portable.
    // An AppImage runs from a read-only mount whose path changes on every launch, so its file sits next to the AppImage instead.
    // A macOS app bundle must not change after it is signed, so its file goes in the user's Application Support folder.
    internal static class PlatformSettingsLocation
    {
        public static string Resolve(string baseDirectory, string fileName)
        {
            string path = Resolve(
                baseDirectory,
                fileName,
                Environment.GetEnvironmentVariable("APPIMAGE"),
                OperatingSystem.IsMacOS(),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

            // Upstream saves without creating the folder, and only Application Support's subfolder can be missing.
            try
            {
                if (Path.GetDirectoryName(path) is { Length: > 0 } directory)
                    Directory.CreateDirectory(directory);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Saving then fails as upstream's does, silently.
            }

            return path;
        }

        internal static string Resolve(string baseDirectory, string fileName, string? appImagePath, bool isMacOs, string homeDirectory)
        {
            if (!string.IsNullOrWhiteSpace(appImagePath) && Path.GetDirectoryName(appImagePath) is { Length: > 0 } appImageDirectory)
                return Path.Combine(appImageDirectory, fileName);

            string normalized = baseDirectory.Replace('\\', '/');
            if (isMacOs && normalized.Contains(".app/Contents/MacOS", StringComparison.Ordinal))
                return Path.Combine(homeDirectory, "Library", "Application Support", "MirrorsEdgeMapManager", fileName);

            return Path.Combine(baseDirectory, fileName);
        }
    }
}
