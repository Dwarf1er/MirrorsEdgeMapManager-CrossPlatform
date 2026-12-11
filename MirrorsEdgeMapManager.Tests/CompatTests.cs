using MirrorsEdgeMapManager.Tests.TestSupport;
using System.Windows.Media.Imaging;

namespace MirrorsEdgeMapManager.Tests
{
    // The WPF stand-ins that upstream's view model compiles against (see MirrorsEdgeMapManager/Compat/README.md).
    public sealed class CompatTests
    {
        // A 2x1 PNG, as the view model receives a map's preview image.
        private static readonly byte[] TwoByOnePng = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAIAAAABCAIAAAB7QOjdAAAAD0lEQVQI12P8z8DAwMAAAAYIAQHDmmDFAAAAAElFTkSuQmCC");

        [Fact]
        public async Task BitmapImage_DecodesItsStreamAsTheViewModelDoes()
        {
            Avalonia.Size size = await HeadlessAvalonia.Session.Dispatch(() =>
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.StreamSource = new MemoryStream(TwoByOnePng);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                return bitmap.Size;
            }, TestContext.Current.CancellationToken);

            Assert.Equal(new Avalonia.Size(2, 1), size);
        }

        [Fact]
        public void Dispatcher_RunsWorkInline_WithoutAnAvaloniaApplication()
        {
            int ran = 0;

            System.Windows.Application.Current.Dispatcher.Invoke(() => ran++);

            Assert.Equal(1, ran);
            Assert.Equal(2, System.Windows.Application.Current.Dispatcher.Invoke(() => 2));
        }

        // Loading the window checks its XAML and bindings. The window is not shown, so the view model fetches no maps.
        [Fact]
        public async Task MainWindow_Loads()
        {
            object? dataContext = await HeadlessAvalonia.Session.Dispatch(
                () => new MainWindow().DataContext, TestContext.Current.CancellationToken);

            Assert.IsType<ViewModels.MainViewModel>(dataContext);
        }
    }
}
