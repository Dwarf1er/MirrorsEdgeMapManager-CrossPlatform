using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Services;
using MirrorsEdgeMapManager.Tests.TestSupport;

namespace MirrorsEdgeMapManager.Tests
{
    // The fork's edit to upstream's PathService: outside Windows, the game's Documents folder is inside its Wine prefix.
    // GameDocuments is static, so every test that sets it is in this class, whose tests xUnit runs one at a time.
    public sealed class PathServiceWineTests : IDisposable
    {
        private readonly TempDirectory _temp = new();

        public void Dispose()
        {
            GameDocuments.GameInstallPath = null;
            _temp.Dispose();
        }

        [Fact]
        public void DocumentsPaths_AreInTheProtonPrefix_ForASteamLibraryGame()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows uses the user's own Documents folder.");

            string steamApps = Path.Combine(_temp.Path, "steamapps");
            string game = Directory.CreateDirectory(Path.Combine(steamApps, "common", "mirrors edge")).FullName;
            string documents = Path.Combine(steamApps, "compatdata", "17410", "pfx", "drive_c", "users", "steamuser", "Documents");
            Directory.CreateDirectory(Path.Combine(documents, "EA Games", "Mirror's Edge"));
            GameDocuments.GameInstallPath = game;

            var paths = new PathService();

            Assert.Equal(documents, paths.GetDocumentsPath());
            Assert.True(paths.DocumentsPathExists());
            Assert.Equal(Path.Combine(documents, "EA Games", "Mirror's Edge", "TdGame", "Published", "CookedPC"), paths.GetCookedPcPath());
            Assert.Equal(Path.Combine(documents, "EA Games", "Mirror's Edge", "TdGame", "Config", "TdEngine.ini"), paths.GetDocumentsTdEngineIniPath());
        }

        [Fact]
        public void DocumentsPath_IsRooted_WithoutAGameFolder()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows uses the user's own Documents folder.");

            GameDocuments.GameInstallPath = null;

            Assert.True(Path.IsPathRooted(new PathService().GetDocumentsPath()));
        }
    }
}
