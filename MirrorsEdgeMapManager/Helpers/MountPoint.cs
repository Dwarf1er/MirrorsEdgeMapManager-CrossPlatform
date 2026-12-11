namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: the drive that holds a path, for upstream's free-space line and its choice between moving and copying maps.
    // Upstream tells drives apart by the path's root, such as C:\, but outside Windows every path starts at "/",
    // so a drive is named by the folder it is mounted at, such as / or a Steam Deck's /run/media/deck/SD.
    internal static class MountPoint
    {
        public static string Find(string path)
        {
            try
            {
                // macOS mounts its own volumes, such as the one that holds /Users, under /System/Volumes,
                // and they share their free space with /, so a Mac's own drive is named /.
                return Find(
                    ResolveLinks(path),
                    DriveInfo.GetDrives()
                        .Select(drive => drive.RootDirectory.FullName)
                        .Where(mount => !mount.StartsWith("/System/Volumes/", StringComparison.Ordinal)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
            {
                return "/";
            }
        }

        // The deepest mount that holds the path, so /home/deck/x is on /home when /home is its own drive.
        internal static string Find(string path, IEnumerable<string> mounts)
        {
            string best = "/";
            foreach (string mount in mounts)
            {
                string trimmed = Path.TrimEndingDirectorySeparator(mount);
                if (trimmed.Length > best.Length
                    && (path.Equals(trimmed, StringComparison.Ordinal) || path.StartsWith(trimmed + "/", StringComparison.Ordinal)))
                {
                    best = trimmed;
                }
            }
            return best;
        }

        // Follows symbolic links along the path, as a folder such as compatdata can link to another drive.
        // The parts that do not exist yet, such as a destination folder, are kept as they are.
        internal static string ResolveLinks(string path)
        {
            string full = Path.GetFullPath(path);
            string current = Path.GetPathRoot(full) ?? "/";
            foreach (string part in full[current.Length..].Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                string next = Path.Combine(current, part);
                try
                {
                    FileSystemInfo entry = Directory.Exists(next) ? new DirectoryInfo(next) : new FileInfo(next);
                    if (entry.LinkTarget != null && entry.ResolveLinkTarget(returnFinalTarget: true) is { } target)
                        next = ResolveLinks(target.FullName);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // A link that cannot be read is treated as a plain folder.
                }
                current = next;
            }
            return current;
        }
    }
}
