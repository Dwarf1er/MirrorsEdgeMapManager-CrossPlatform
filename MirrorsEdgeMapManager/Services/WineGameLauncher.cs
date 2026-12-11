using MirrorsEdgeMapManager.Helpers;
using System.Diagnostics;
using System.IO;

namespace MirrorsEdgeMapManager.Services
{
    internal interface IGameProcessStarter
    {
        void Start(string fileName, string arguments, string workingDirectory, IReadOnlyDictionary<string, string> environment);
    }

    // Fork: launches the game outside Windows, where it runs through Wine. Upstream's GameService.LaunchGame calls it there.
    // A copy in Steam's Proton prefix, or a Steam copy with no prefix at all, starts through the native Steam client,
    // so Steam applies its Proton version and launch options.
    // Any other copy starts with the Wine that owns its prefix, including a Steam client that runs inside a bottle.
    internal sealed class WineGameLauncher
    {
        private const string FlatpakSteamId = "com.valvesoftware.Steam";

        private readonly IGameProcessStarter _processStarter;
        private readonly Func<WinePrefix?, WineCommand> _resolveWine;
        private readonly Func<string?> _findSteamCommand;

        public WineGameLauncher()
            : this(
                new GameProcessStarter(),
                prefix => WineRunner.Resolve(
                    prefix,
                    Environment.GetEnvironmentVariable("PATH"),
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)),
                () => FindSteamCommand(
                    Environment.GetEnvironmentVariable("PATH"),
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)))
        {
        }

        internal WineGameLauncher(IGameProcessStarter processStarter, Func<WinePrefix?, WineCommand> resolveWine, Func<string?> findSteamCommand)
        {
            _processStarter = processStarter;
            _resolveWine = resolveWine;
            _findSteamCommand = findSteamCommand;
        }

        // Returns upstream's result shape, so its launch error dialog shows the reason.
        public static (bool success, string message) Launch(string executablePath, bool isSteamCopy)
        {
            try
            {
                new WineGameLauncher().Start(executablePath, isSteamCopy);
                return (true, "Game launched successfully");
            }
            catch (WineLaunchException ex)
            {
                return (false, ex.Message);
            }
        }

        internal void Start(string executablePath, bool isSteamCopy)
        {
            string? binaries = Path.GetDirectoryName(executablePath);
            if (string.IsNullOrWhiteSpace(binaries) || !Directory.Exists(binaries))
                throw new WineLaunchException("Game executable not found");

            WinePrefix? prefix = WinePrefix.ForGame(Path.GetDirectoryName(binaries));

            if (prefix?.IsProton == true || (isSteamCopy && prefix == null))
            {
                string steam = _findSteamCommand() ?? throw new WineLaunchException(
                    "Could not find the steam command. Start Mirror's Edge from Steam.");
                StartProcess(steam, $"-applaunch {WinePrefix.SteamAppId}", binaries, new Dictionary<string, string>(), "Steam could not start Mirror's Edge.");
                return;
            }

            string target = executablePath;
            string targetArguments = string.Empty;
            string workingDirectory = binaries;

            if (isSteamCopy)
            {
                string steamExe = FindSteamExeAbove(binaries) ?? throw new WineLaunchException(
                    "Could not find the Steam client that this copy of Mirror's Edge belongs to. Start the game from Steam.");
                target = steamExe;
                targetArguments = $"-applaunch {WinePrefix.SteamAppId}";
                workingDirectory = Path.GetDirectoryName(steamExe)!;
            }

            WineCommand wine = _resolveWine(prefix);

            var environment = new Dictionary<string, string>();
            if (wine.PrefixPath != null)
                environment["WINEPREFIX"] = wine.PrefixPath;

            string wineArguments = $"\"{target}\"" + (targetArguments.Length > 0 ? " " + targetArguments : string.Empty);
            StartProcess(wine.WinePath, wineArguments, workingDirectory, environment, "Wine could not start Mirror's Edge.");
        }

        private void StartProcess(string fileName, string arguments, string workingDirectory, IReadOnlyDictionary<string, string> environment, string failureMessage)
        {
            try
            {
                _processStarter.Start(fileName, arguments, workingDirectory, environment);
            }
            catch (Exception ex) when (ex is not WineLaunchException)
            {
                throw new WineLaunchException($"{failureMessage} {ex.Message}", ex);
            }
        }

        // Looks for the steam command on PATH, then for the launcher that a Flatpak install of Steam exports.
        internal static string? FindSteamCommand(string? pathVariable, string homeDirectory) =>
            ExecutableLocator.Find("steam", pathVariable,
            [
                Path.Combine("/var/lib/flatpak/exports/bin", FlatpakSteamId),
                Path.Combine(homeDirectory, ".local", "share", "flatpak", "exports", "bin", FlatpakSteamId),
            ]);

        // A Steam library inside a bottle is <Steam>/steamapps/common/<game>, and steam.exe is in <Steam>.
        private static string? FindSteamExeAbove(string binaries)
        {
            for (DirectoryInfo? current = new DirectoryInfo(binaries); current != null; current = current.Parent)
            {
                if (!current.Name.Equals("steamapps", StringComparison.OrdinalIgnoreCase) || current.Parent == null)
                    continue;

                string? steamExe = Directory.EnumerateFiles(current.Parent.FullName)
                    .FirstOrDefault(file => Path.GetFileName(file).Equals("steam.exe", StringComparison.OrdinalIgnoreCase));
                if (steamExe != null)
                    return steamExe;
            }
            return null;
        }
    }

    internal sealed class GameProcessStarter : IGameProcessStarter
    {
        public void Start(string fileName, string arguments, string workingDirectory, IReadOnlyDictionary<string, string> environment)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                WorkingDirectory = workingDirectory,
                UseShellExecute = false
            };
            foreach (var (name, value) in environment)
                startInfo.Environment[name] = value;

            Process.Start(startInfo)?.Dispose();
        }
    }
}
