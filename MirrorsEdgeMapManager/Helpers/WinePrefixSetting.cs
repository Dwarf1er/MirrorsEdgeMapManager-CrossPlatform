namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: the Wine prefix set by hand, for a game whose prefix Map Manager cannot find on its own.
    // It is a file of its own, memm-wine.ini next to memm.ini, because upstream rewrites memm.ini with only its own settings:
    //
    //     [Wine]
    //     Prefix=~/Games/MirrorsEdge/prefix
    internal static class WinePrefixSetting
    {
        internal const string FileName = "memm-wine.ini";

        public static string? Read() =>
            Read(
                PlatformSettingsLocation.Resolve(AppDomain.CurrentDomain.BaseDirectory, FileName),
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));

        internal static string? Read(string file, string homeDirectory)
        {
            string[] lines;
            try
            {
                if (!File.Exists(file))
                    return null;
                lines = File.ReadAllLines(file);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return null;
            }

            foreach (string line in lines)
            {
                string[] parts = line.Split('=', 2);
                if (parts.Length != 2 || !parts[0].Trim().Equals("Prefix", StringComparison.OrdinalIgnoreCase))
                    continue;

                string value = parts[1].Trim().Trim('"');
                if (value.Length == 0)
                    return null;
                return value == "~" ? homeDirectory
                    : value.StartsWith("~/", StringComparison.Ordinal) ? Path.Combine(homeDirectory, value[2..])
                    : value;
            }
            return null;
        }
    }
}
