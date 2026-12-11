using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Services;
using MirrorsEdgeMapManager.Tests.TestSupport;

namespace MirrorsEdgeMapManager.Tests
{
    // Outside Windows, upstream's storage line and its choice between moving and copying maps go by the drive's mount.
    public sealed class MountPointTests : IDisposable
    {
        private static readonly string[] Mounts = ["/", "/home", "/run/media/deck/SD card", "/proc"];

        private readonly TempDirectory _temp = new();

        public void Dispose() => _temp.Dispose();

        [Theory]
        [InlineData("/usr/share/games", "/")]
        [InlineData("/home/deck/.local/share/Steam/steamapps/common/mirrors edge", "/home")]
        [InlineData("/run/media/deck/SD card/steamapps/common/mirrors edge", "/run/media/deck/SD card")]
        [InlineData("/run/media/deck/SD card", "/run/media/deck/SD card")]
        [InlineData("/homework/maps", "/")]
        public void Find_ReturnsTheDeepestMountThatHoldsThePath(string path, string expected)
        {
            Assert.Equal(expected, MountPoint.Find(path, Mounts));
        }

        [Fact]
        public void ResolveLinks_FollowsALinkedFolder()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows tells drives apart by their letter.");

            string target = Directory.CreateDirectory(Path.Combine(_temp.Path, "sd", "compatdata")).FullName;
            string link = Path.Combine(Directory.CreateDirectory(Path.Combine(_temp.Path, "steamapps")).FullName, "compatdata");
            Directory.CreateSymbolicLink(link, target);

            Assert.Equal(
                Path.Combine(MountPoint.ResolveLinks(target), "17410", "pfx"),
                MountPoint.ResolveLinks(Path.Combine(link, "17410", "pfx")));
        }

        [Fact]
        public void PathService_NamesTheMountAndItsFreeSpace()
        {
            Assert.SkipWhen(OperatingSystem.IsWindows(), "Windows tells drives apart by their letter.");

            var paths = new PathService();
            string mount = paths.GetDriveLetter(_temp.Path);

            Assert.StartsWith("/", mount);
            Assert.Equal(mount, paths.GetDriveLetter(Path.Combine(_temp.Path, "not", "created", "yet")));
            Assert.True(paths.GetDriveFreeSpace(_temp.Path) > 0);
        }
    }
}
