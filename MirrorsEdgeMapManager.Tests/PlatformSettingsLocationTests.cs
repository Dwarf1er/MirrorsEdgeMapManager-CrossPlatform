using MirrorsEdgeMapManager.Helpers;

namespace MirrorsEdgeMapManager.Tests
{
    public sealed class PlatformSettingsLocationTests
    {
        private const string FileName = "memm.ini";

        [Fact]
        public void Resolve_KeepsAReadOnlyInstallsFileInTheConfigFolder()
        {
            string config = Path.Combine(Path.GetTempPath(), "home", ".config");

            Assert.Equal(Path.Combine(config, "mirrors-edge-map-manager", FileName),
                PlatformSettingsLocation.Resolve("/opt/mirrors-edge-map-manager/", FileName, null, isMacOs: false, "/home/player", config));
        }

        [Fact]
        public void IsWritable_TellsAWritableFolderFromAMissingOne()
        {
            DirectoryInfo temp = Directory.CreateTempSubdirectory();
            try
            {
                Assert.True(PlatformSettingsLocation.IsWritable(temp.FullName));
                Assert.False(PlatformSettingsLocation.IsWritable(Path.Combine(temp.FullName, "missing")));
                Assert.Empty(temp.GetFiles());
            }
            finally
            {
                temp.Delete(recursive: true);
            }
        }

        [Fact]
        public void Resolve_KeepsTheFileNextToTheExecutable()
        {
            string baseDirectory = Path.Combine(Path.GetTempPath(), "MapManager");

            Assert.Equal(Path.Combine(baseDirectory, FileName),
                PlatformSettingsLocation.Resolve(baseDirectory, FileName, appImagePath: null, isMacOs: false, homeDirectory: "/home/player"));
        }

        [Fact]
        public void Resolve_KeepsAnAppImagesFileNextToTheAppImage_NotInItsReadOnlyMount()
        {
            string appImage = Path.Combine(Path.GetTempPath(), "Downloads", "MirrorsEdgeMapManager-x86_64.AppImage");

            Assert.Equal(Path.Combine(Path.GetTempPath(), "Downloads", FileName),
                PlatformSettingsLocation.Resolve("/tmp/.mount_Mirror1a2b3c/usr/bin/", FileName, appImage, isMacOs: false, homeDirectory: "/home/player"));
        }

        [Fact]
        public void Resolve_KeepsAMacAppBundlesFileInApplicationSupport()
        {
            string home = Path.Combine(Path.GetTempPath(), "home");

            Assert.Equal(Path.Combine(home, "Library", "Application Support", "MirrorsEdgeMapManager", FileName),
                PlatformSettingsLocation.Resolve("/Applications/Mirror's Edge Map Manager.app/Contents/MacOS/", FileName, null, isMacOs: true, home));
            Assert.Equal(Path.Combine("/Users/player/MapManager/", FileName),
                PlatformSettingsLocation.Resolve("/Users/player/MapManager/", FileName, null, isMacOs: true, home));
        }
    }
}
