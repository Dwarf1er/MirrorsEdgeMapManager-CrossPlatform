using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Tests.TestSupport;

namespace MirrorsEdgeMapManager.Tests
{
    // The prefix that both the Documents folder and the launcher use: set by hand, found from the game folder, or Heroic's.
    public sealed class WinePrefixForGameTests : IDisposable
    {
        private readonly TempDirectory _temp = new();

        public void Dispose() => _temp.Dispose();

        private string CreatePrefix(params string[] parts)
        {
            string prefix = Path.Combine([_temp.Path, .. parts]);
            Directory.CreateDirectory(Path.Combine(prefix, "drive_c", "users", "alice"));
            File.WriteAllText(Path.Combine(prefix, "system.reg"), string.Empty);
            return prefix;
        }

        private static string? NoHeroic(string game) => null;

        [Fact]
        public void TheSettingComesFirst()
        {
            string set = CreatePrefix("set");
            string game = Directory.CreateDirectory(Path.Combine(CreatePrefix("enclosing"), "drive_c", "Games", "Mirror's Edge")).FullName;

            Assert.Equal(set, WinePrefix.ForGame(game, set, NoHeroic)?.Path);
        }

        [Fact]
        public void TheGameFolderComesBeforeHeroic()
        {
            string enclosing = CreatePrefix("enclosing");
            string game = Directory.CreateDirectory(Path.Combine(enclosing, "drive_c", "Games", "Mirror's Edge")).FullName;
            string heroic = CreatePrefix("heroic");

            Assert.Equal(enclosing, WinePrefix.ForGame(game, null, _ => heroic)?.Path);
        }

        [Fact]
        public void HeroicsPrefix_IsUsed_ForAGameOutsideAPrefix()
        {
            string game = Directory.CreateDirectory(Path.Combine(_temp.Path, "Games", "Heroic", "Mirrors Edge")).FullName;
            string heroic = CreatePrefix("Prefixes", "default", "Mirrors Edge");

            WinePrefix? prefix = WinePrefix.ForGame(game, null, found => found == game ? heroic : null);

            Assert.NotNull(prefix);
            Assert.Equal(heroic, prefix.Path);
            Assert.False(prefix.IsProton);
            Assert.Equal(Path.Combine(heroic, "drive_c", "users", "alice", "Documents"), prefix.DocumentsPath);
        }

        [Fact]
        public void ASettingThatIsNotAPrefix_IsIgnored()
        {
            string notAPrefix = Directory.CreateDirectory(Path.Combine(_temp.Path, "empty")).FullName;

            Assert.Null(WinePrefix.ForGame(null, notAPrefix, NoHeroic));
        }

        [Fact]
        public void AtPath_UsesTheWinePrefixInsideAProtonFolder()
        {
            string compatData = Path.Combine(_temp.Path, "steamapps", "compatdata", "17410");
            string pfx = Path.Combine(compatData, "pfx");
            Directory.CreateDirectory(Path.Combine(pfx, "drive_c", "users", "steamuser"));

            WinePrefix? prefix = WinePrefix.AtPath(compatData + "/");

            Assert.NotNull(prefix);
            Assert.Equal(pfx, prefix.Path);
            Assert.True(prefix.IsProton);
            Assert.Equal("steamuser", prefix.UserName);
        }

        [Theory]
        [InlineData("[Wine]\nPrefix=/games/prefix\n", "/games/prefix")]
        [InlineData("; comment\nprefix = \"~/Games/My Prefix\"\n", "HOME/Games/My Prefix")]
        [InlineData("[Wine]\nPrefix=\n", null)]
        [InlineData("[Wine]\n", null)]
        public void Setting_IsReadFromItsFile(string content, string? expected)
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "memm-wine.ini is only read outside Windows, where paths use /.");

            string home = Path.Combine(_temp.Path, "home");
            string file = Path.Combine(_temp.Path, WinePrefixSetting.FileName);
            File.WriteAllText(file, content);

            Assert.Equal(expected?.Replace("HOME", home), WinePrefixSetting.Read(file, home));
        }

        [Fact]
        public void Setting_IsNull_WithoutItsFile()
        {
            Assert.Null(WinePrefixSetting.Read(Path.Combine(_temp.Path, "missing.ini"), _temp.Path));
        }
    }
}
