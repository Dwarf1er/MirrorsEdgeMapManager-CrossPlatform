using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using Avalonia.Threading;

namespace Microsoft.Win32
{
    // Fork: WPF's folder dialog, which upstream's view model opens to select the game folder, on top of Avalonia's folder picker
    // (see Compat/README.md). Avalonia's picker is asynchronous, so ShowDialog waits for it in a nested dispatcher frame,
    // as WPF's modal dialog does. The window keeps rendering while the picker is open.
    public sealed class OpenFolderDialog
    {
        public string Title { get; set; } = string.Empty;

        public string? InitialDirectory { get; set; }

        public string FolderName { get; private set; } = string.Empty;

        public bool? ShowDialog()
        {
            Task<string?> pick = PickFolderAsync();
            if (!pick.IsCompleted)
            {
                var frame = new DispatcherFrame();
                pick.ContinueWith(_ => frame.Continue = false, TaskScheduler.FromCurrentSynchronizationContext());
                Dispatcher.UIThread.PushFrame(frame);
            }

            string? folder = pick.GetAwaiter().GetResult();
            if (string.IsNullOrWhiteSpace(folder))
                return false;

            FolderName = folder;
            return true;
        }

        private async Task<string?> PickFolderAsync()
        {
            var window = (Avalonia.Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime)?.MainWindow;
            if (window == null)
                return null;

            IStorageProvider storage = TopLevel.GetTopLevel(window)!.StorageProvider;
            var options = new FolderPickerOpenOptions
            {
                Title = Title,
                AllowMultiple = false
            };

            if (!string.IsNullOrEmpty(InitialDirectory) && Directory.Exists(InitialDirectory))
                options.SuggestedStartLocation = await storage.TryGetFolderFromPathAsync(InitialDirectory);

            IReadOnlyList<IStorageFolder> folders = await storage.OpenFolderPickerAsync(options);
            return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
        }
    }
}
