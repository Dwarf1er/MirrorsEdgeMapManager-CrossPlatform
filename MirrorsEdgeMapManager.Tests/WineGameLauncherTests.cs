using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Services;
using MirrorsEdgeMapManager.Tests.TestSupport;
using System.ComponentModel;

namespace MirrorsEdgeMapManager.Tests
{
    public sealed class WineGameLauncherTests : IDisposable
    {
        private const int ErrorFileNotFound = 2;
        private const string Steam = "/fake/steam";

        private readonly TempDirectory _temp = new();
        private readonly FakeProcessStarter _starter = new();

        public void Dispose() => _temp.Dispose();

        [Fact]
        public void Start_StartsTheGameWithTheWineThatOwnsItsPrefix()
        {
            string prefix = CreatePrefix("bottle");
            string exe = CreateGameExe(Path.Combine(prefix, "drive_c", "Games", "Mirror's Edge"));

            CreateLauncher().Start(exe, isSteamCopy: false);

            ProcessStart start = Assert.Single(_starter.Starts);
            Assert.Equal("/fake/wine", start.FileName);
            Assert.Equal($"\"{exe}\"", start.Arguments);
            Assert.Equal(Path.GetDirectoryName(exe), start.WorkingDirectory);
            Assert.Equal(prefix, start.Environment["WINEPREFIX"]);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Start_StartsAGameInTheProtonPrefixThroughSteam(bool isSteamCopy)
        {
            string steamApps = Path.Combine(_temp.Path, "library", "steamapps");
            Directory.CreateDirectory(Path.Combine(steamApps, "compatdata", "17410", "pfx"));
            string exe = CreateGameExe(Path.Combine(steamApps, "common", "mirrors edge"));

            CreateLauncher().Start(exe, isSteamCopy);

            ProcessStart start = Assert.Single(_starter.Starts);
            Assert.Equal(Steam, start.FileName);
            Assert.Equal("-applaunch 17410", start.Arguments);
            Assert.Empty(start.Environment);
        }

        [Fact]
        public void Start_StartsASteamCopyWithoutAPrefixThroughSteam()
        {
            string exe = CreateGameExe(Path.Combine(_temp.Path, "library", "steamapps", "common", "mirrors edge"));

            CreateLauncher().Start(exe, isSteamCopy: true);

            Assert.Equal(Steam, Assert.Single(_starter.Starts).FileName);
        }

        [Fact]
        public void Start_ReportsAMissingSteamCommand()
        {
            string exe = CreateGameExe(Path.Combine(_temp.Path, "library", "steamapps", "common", "mirrors edge"));
            var launcher = new WineGameLauncher(_starter, prefix => new WineCommand("/fake/wine", prefix?.Path), () => null);

            var ex = Assert.Throws<WineLaunchException>(() => launcher.Start(exe, isSteamCopy: true));

            Assert.Contains("steam command", ex.Message);
            Assert.Empty(_starter.Starts);
        }

        [Fact]
        public void Start_StartsASteamCopyInsideABottleWithThatBottlesSteamClient()
        {
            string prefix = CreatePrefix("bottle");
            string steamDirectory = Directory.CreateDirectory(Path.Combine(prefix, "drive_c", "Program Files (x86)", "Steam")).FullName;
            string steamExe = Path.Combine(steamDirectory, "steam.exe");
            File.WriteAllBytes(steamExe, Array.Empty<byte>());
            string exe = CreateGameExe(Path.Combine(steamDirectory, "steamapps", "common", "mirrors edge"));

            CreateLauncher().Start(exe, isSteamCopy: true);

            ProcessStart start = Assert.Single(_starter.Starts);
            Assert.Equal($"\"{steamExe}\" -applaunch 17410", start.Arguments);
            Assert.Equal(steamDirectory, start.WorkingDirectory);
            Assert.Equal(prefix, start.Environment["WINEPREFIX"]);
        }

        [Fact]
        public void Start_ReportsAPrefixThatAnotherProgramManages_WithoutStartingAnything()
        {
            string prefix = CreatePrefix("bottle");
            string exe = CreateGameExe(Path.Combine(prefix, "drive_c", "Games", "Mirror's Edge"));
            var launcher = new WineGameLauncher(_starter, _ => throw new WineLaunchException("Start the game from Lutris."), () => Steam);

            var ex = Assert.Throws<WineLaunchException>(() => launcher.Start(exe, isSteamCopy: false));

            Assert.Equal("Start the game from Lutris.", ex.Message);
            Assert.Empty(_starter.Starts);
        }

        [Fact]
        public void Start_NamesWineWhenItFailsToStart()
        {
            string prefix = CreatePrefix("bottle");
            string exe = CreateGameExe(Path.Combine(prefix, "drive_c", "Games", "Mirror's Edge"));
            _starter.Failure = new Win32Exception(ErrorFileNotFound);

            var ex = Assert.Throws<WineLaunchException>(() => CreateLauncher().Start(exe, isSteamCopy: false));

            Assert.StartsWith("Wine could not start Mirror's Edge.", ex.Message);
        }

        private WineGameLauncher CreateLauncher() =>
            new(_starter, prefix => new WineCommand("/fake/wine", prefix?.Path), () => Steam);

        private string CreatePrefix(string name)
        {
            string prefix = Directory.CreateDirectory(Path.Combine(_temp.Path, name)).FullName;
            File.WriteAllText(Path.Combine(prefix, "system.reg"), "WINE REGISTRY Version 2\n");
            return prefix;
        }

        private static string CreateGameExe(string gameDirectory)
        {
            string binaries = Directory.CreateDirectory(Path.Combine(gameDirectory, "Binaries")).FullName;
            string exe = Path.Combine(binaries, "MirrorsEdge.exe");
            File.WriteAllBytes(exe, Array.Empty<byte>());
            return exe;
        }

        private sealed record ProcessStart(string FileName, string Arguments, string WorkingDirectory, IReadOnlyDictionary<string, string> Environment);

        private sealed class FakeProcessStarter : IGameProcessStarter
        {
            public List<ProcessStart> Starts { get; } = new();
            public Exception? Failure { get; set; }

            public void Start(string fileName, string arguments, string workingDirectory, IReadOnlyDictionary<string, string> environment)
            {
                Starts.Add(new ProcessStart(fileName, arguments, workingDirectory, environment));
                if (Failure != null)
                    throw Failure;
            }
        }
    }
}
