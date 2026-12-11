using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(MirrorsEdgeMapManager.Tests.TestSupport.HeadlessAvalonia))]

namespace MirrorsEdgeMapManager.Tests.TestSupport
{
    // Runs the app headlessly, so tests get a real Avalonia UI thread and dispatcher.
    // Skia renders and decodes images, as it does in the app.
    public static class HeadlessAvalonia
    {
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>()
                .UseSkia()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });

        // The tests share one session that lives as long as the test process, because disposing a session hangs.
        public static HeadlessUnitTestSession Session =>
            HeadlessUnitTestSession.GetOrStartForAssembly(typeof(HeadlessAvalonia).Assembly);
    }
}
