using System.Diagnostics;

namespace MirrorsEdgeMapManager.Helpers
{
    // Opens a web page in the default browser, as upstream's dialogs do with the shell.
    // Outside Windows, .NET hands the URL to xdg-open or open.
    internal static class UrlLauncher
    {
        public static void Open(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true })?.Dispose();
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
            {
                // No browser could be started, and the dialog stays open with the link shown.
            }
        }
    }
}
