using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Tests.TestSupport;

namespace MirrorsEdgeMapManager.Tests
{
    // Heroic's prefixes are only looked for outside Windows, where its files hold Unix paths.
    public sealed class HeroicPrefixLocatorTests : IDisposable
    {
        private readonly TempDirectory _temp = new();

        public void Dispose() => _temp.Dispose();

        private string Config => Path.Combine(_temp.Path, "config", "heroic");

        private string Home => Path.Combine(_temp.Path, "home");

        private string? Locate(string game) => HeroicPrefixLocator.FindPrefixPath(game, [Path.Combine(_temp.Path, "missing"), Config], Home);

        private void Write(string relativePath, string json)
        {
            string file = Path.Combine(Config, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, json);
        }

        [Fact]
        public void FindsThePrefixOfAGogGame()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Heroic\'s prefixes are only looked for outside Windows.");

            string game = Path.Combine(_temp.Path, "Games", "Heroic", "Mirrors Edge");
            Write("gog_store/installed.json", $$"""
                {"installed": [
                  {"appName": "1111", "install_path": "/elsewhere/Other Game"},
                  {"appName": "1207658680", "install_path": "{{game}}/", "platform": "windows"}
                ]}
                """);
            Write("GamesConfig/1207658680.json", """
                {"1207658680": {"winePrefix": "~/Games/Heroic/Prefixes/default/Mirrors Edge", "wineVersion": {"type": "proton"}}, "version": "v0"}
                """);

            Assert.Equal(Path.Combine(Home, "Games", "Heroic", "Prefixes", "default", "Mirrors Edge"), Locate(game));
        }

        [Fact]
        public void FindsThePrefixOfAGameAddedByHand()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Heroic\'s prefixes are only looked for outside Windows.");

            string game = Path.Combine(_temp.Path, "Games", "mirrors edge");
            Write("sideload_apps/library.json", $$$"""
                {"games": [{"app_name": "abc123", "runner": "sideload", "install": {"executable": "{{{game}}}/Binaries/MirrorsEdge.exe", "platform": "windows"}}]}
                """);
            Write("GamesConfig/abc123.json", """{"abc123": {"winePrefix": "/prefixes/me"}}""");

            Assert.Equal("/prefixes/me", Locate(game));
        }

        [Fact]
        public void ReturnsNull_ForAGameHeroicDoesNotKnow()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Heroic\'s prefixes are only looked for outside Windows.");

            Write("gog_store/installed.json", """{"installed": [{"appName": "1207658680", "install_path": "/elsewhere/mirrors edge"}]}""");
            Write("GamesConfig/1207658680.json", """{"1207658680": {"winePrefix": "/prefixes/me"}}""");

            Assert.Null(Locate(Path.Combine(_temp.Path, "mirrors edge")));
        }

        [Fact]
        public void ReturnsNull_ForBrokenFiles()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Heroic\'s prefixes are only looked for outside Windows.");

            string game = Path.Combine(_temp.Path, "mirrors edge");
            Write("gog_store/installed.json", $$"""{"installed": [{"appName": "1207658680", "install_path": "{{game}}"}]}""");
            Write("GamesConfig/1207658680.json", "{ not json");
            Write("sideload_apps/library.json", """{"games": "nope"}""");

            Assert.Null(Locate(game));
        }
    }
}
