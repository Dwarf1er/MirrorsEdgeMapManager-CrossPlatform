using Avalonia;

namespace MirrorsEdgeMapManager
{
    // Fork: the entry point, which upstream's WPF App.xaml provides.
    internal static class Program
    {
        // Avalonia, third-party APIs and SynchronizationContext-reliant code must not run before AppMain is called.
        [STAThread]
        public static int Main(string[] args) =>
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

        // Also used by the visual designer.
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .LogToTrace();
    }
}
