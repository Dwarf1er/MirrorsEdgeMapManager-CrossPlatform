using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Tests.TestSupport;

namespace MirrorsEdgeMapManager.Tests
{
    public sealed class WinePrefixTests : IDisposable
    {
        private readonly TempDirectory _temp = new();

        public void Dispose() => _temp.Dispose();

        [Fact]
        public void Find_ReturnsTheProtonPrefix_ForASteamLibraryGame()
        {
            string steamApps = Path.Combine(_temp.Path, "steamapps");
            string game = Directory.CreateDirectory(Path.Combine(steamApps, "common", "mirrors edge")).FullName;
            string pfx = Directory.CreateDirectory(Path.Combine(steamApps, "compatdata", "17410", "pfx")).FullName;

            WinePrefix? prefix = WinePrefix.Find(game);

            Assert.NotNull(prefix);
            Assert.Equal(pfx, prefix.Path);
            Assert.True(prefix.IsProton);
            Assert.Equal(Path.Combine(pfx, "drive_c", "users", "steamuser", "Documents"), prefix.DocumentsPath);
        }

        [Fact]
        public void Find_ReturnsThePrefixWhoseDriveCHoldsTheGame()
        {
            string prefixPath = CreatePrefix("bottle", "alice", "Public");
            string game = Directory.CreateDirectory(Path.Combine(prefixPath, "drive_c", "Games", "Mirror's Edge")).FullName;

            WinePrefix? prefix = WinePrefix.Find(game);

            Assert.NotNull(prefix);
            Assert.Equal(prefixPath, prefix.Path);
            Assert.False(prefix.IsProton);
            Assert.Equal(Path.Combine(prefixPath, "drive_c", "users", "alice", "Documents"), prefix.DocumentsPath);
        }

        [Fact]
        public void Find_PrefersTheUserWhoseDocumentsHoldTheGamesFolder()
        {
            string prefixPath = CreatePrefix("bottle", "aaa", "crossover");
            Directory.CreateDirectory(Path.Combine(prefixPath, "drive_c", "users", "crossover", "Documents", "EA Games", "Mirror's Edge"));
            string game = Directory.CreateDirectory(Path.Combine(prefixPath, "drive_c", "Games", "Mirror's Edge")).FullName;

            Assert.Equal("crossover", WinePrefix.Find(game)?.UserName);
        }

        [Fact]
        public void Find_ReturnsNull_ForADriveCWithoutARegistry()
        {
            string game = Directory.CreateDirectory(Path.Combine(_temp.Path, "copy", "drive_c", "Games", "Mirror's Edge")).FullName;

            Assert.Null(WinePrefix.Find(game));
        }

        [Fact]
        public void Find_ReturnsNull_OutsideAnyPrefix()
        {
            string game = Directory.CreateDirectory(Path.Combine(_temp.Path, "Games", "Mirror's Edge")).FullName;

            Assert.Null(WinePrefix.Find(game));
            Assert.Null(WinePrefix.Find(null));
            Assert.Null(WinePrefix.Find("  "));
        }

        private string CreatePrefix(string name, params string[] users)
        {
            string prefix = Directory.CreateDirectory(Path.Combine(_temp.Path, name)).FullName;
            File.WriteAllText(Path.Combine(prefix, "system.reg"), "WINE REGISTRY Version 2\n");
            foreach (string user in users)
                Directory.CreateDirectory(Path.Combine(prefix, "drive_c", "users", user));
            return prefix;
        }
    }
}
