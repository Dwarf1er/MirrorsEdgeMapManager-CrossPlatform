using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using DialogHostAvalonia;

namespace MirrorsEdgeMapManager.Helpers
{
    // Shared card layout for the dialogs shown in the RootDialog DialogHost, matching upstream's WPF dialogs.
    public abstract class DialogContent : UserControl
    {
        public const string RootDialogIdentifier = "RootDialog";

        protected static Border CreateCard(Control child, double minWidth = 300, double maxWidth = 500) => new()
        {
            BorderBrush = Brushes.LightGray,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(8),
            Background = Brushes.White,
            Padding = new Thickness(20),
            MinWidth = minWidth,
            MaxWidth = maxWidth,
            Child = child
        };

        protected static TextBlock CreateTitle(string title) => new()
        {
            Text = title,
            FontSize = 18,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(0, 0, 0, 16)
        };

        protected static TextBlock CreateMessage(string? message = null) => new()
        {
            Text = message,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 16),
            MaxWidth = 450
        };

        // Raised buttons use Material.Avalonia's default button theme.
        protected static Button CreateButton(string content, object? result)
        {
            var button = new Button { Content = content };
            button.Click += (_, _) => Close(result);
            return button;
        }

        protected static ControlTheme? FindTheme(string key) =>
            Application.Current?.TryGetResource(key, null, out object? theme) == true ? theme as ControlTheme : null;

        protected static void Close(object? result)
        {
            if (DialogHost.IsDialogOpen(RootDialogIdentifier))
                DialogHost.Close(RootDialogIdentifier, result);
        }
    }
}
