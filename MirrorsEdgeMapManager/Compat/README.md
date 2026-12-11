# WPF compatibility layer (fork only)

Upstream's view model calls a small part of WPF: the application dispatcher, `BitmapImage` for map previews,
and WPF's folder dialog. The types in this folder provide that part on top of Avalonia, under the WPF names,
so `ViewModels/MainViewModel.cs` compiles unchanged and merges without conflicts.

Only what upstream code uses is here. When an upstream merge fails to build because it
calls a WPF member that is missing, add that member here rather than editing the upstream file.

| File | Stands in for |
| --- | --- |
| `WpfApplication.cs` | `System.Windows.Application.Current` (`Dispatcher`) |
| `WpfThreading.cs` | `System.Windows.Threading.Dispatcher` (`Invoke`) |
| `WpfImaging.cs` | `System.Windows.Media.Imaging` (`BitmapImage`, `BitmapCacheOption`) |
| `Win32OpenFolderDialog.cs` | `Microsoft.Win32.OpenFolderDialog` |
