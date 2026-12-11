using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Services;
using System.Text;

namespace MirrorsEdgeMapManager
{
    // Fork: the Avalonia counterpart of upstream's App.xaml.cs.
    public partial class App : Application
    {
        public override void Initialize() => AvaloniaXamlLoader.Load(this);

        public override void OnFrameworkInitializationCompleted()
        {
            // As upstream: the game's config files use Windows code pages.
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                SteamGameFolder.SaveIfUnset(new ConfigurationService());
                desktop.MainWindow = new MainWindow();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
