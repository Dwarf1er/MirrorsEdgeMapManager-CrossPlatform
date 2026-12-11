using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using DialogHostAvalonia;
using MirrorsEdgeMapManager.ViewModels;
using System.Text.RegularExpressions;

namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: the Avalonia counterpart of upstream's Helpers/DialogHelper.cs, with the same members, so the view model calls it unchanged.
    public static class DialogHelper
    {
        private static bool _isDialogOpen = false;
        private static readonly object _dialogLock = new object();

        public static async Task<bool> ShowConfirmationAsync(string title, string message)
        {
            if (!TryBeginDialog())
                return false;

            try
            {
                var result = await UiThread.InvokeAsync(() =>
                    DialogHost.Show(new ConfirmationDialog(title, message), DialogContent.RootDialogIdentifier));
                return result is bool boolResult && boolResult;
            }
            finally
            {
                EndDialog();
            }
        }

        public static async Task ShowMessageAsync(string title, string message, MessageType messageType = MessageType.Information)
        {
            if (!TryBeginDialog())
                return;

            try
            {
                await UiThread.InvokeAsync(() =>
                    DialogHost.Show(new MessageDialog(title, message, messageType), DialogContent.RootDialogIdentifier));
            }
            finally
            {
                EndDialog();
            }
        }

        public static async void ShowMessage(string title, string message, MessageType messageType = MessageType.Information)
        {
            await ShowMessageAsync(title, message, messageType);
        }

        public static async Task ShowDependenciesDialogAsync(MainViewModel viewModel)
        {
            if (!TryBeginDialog())
                return;

            try
            {
                await UiThread.InvokeAsync(() =>
                    DialogHost.Show(new DependenciesDialogContent(viewModel), DialogContent.RootDialogIdentifier));
            }
            finally
            {
                EndDialog();
            }
        }

        // As upstream, a dialog requested while another is open is dropped rather than queued.
        private static bool TryBeginDialog()
        {
            lock (_dialogLock)
            {
                if (_isDialogOpen)
                    return false;
                _isDialogOpen = true;
                return true;
            }
        }

        private static void EndDialog()
        {
            lock (_dialogLock)
            {
                _isDialogOpen = false;
            }
        }

        public enum MessageType
        {
            Information,
            Warning,
            Error,
            Success
        }
    }

    public class ConfirmationDialog : DialogContent
    {
        public ConfirmationDialog(string title, string message)
        {
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            };
            buttonPanel.Children.Add(CreateButton("Yes", true));
            buttonPanel.Children.Add(CreateButton("No", false));

            var stackPanel = new StackPanel();
            stackPanel.Children.Add(CreateTitle(title));
            stackPanel.Children.Add(CreateMessage(message));
            stackPanel.Children.Add(buttonPanel);

            Content = CreateCard(stackPanel);
        }
    }

    public class MessageDialog : DialogContent
    {
        public MessageDialog(string title, string message, DialogHelper.MessageType messageType)
        {
            var messageText = CreateMessage();
            ParseAndAddInlines(messageText, message);

            var okButton = CreateButton("OK", null);
            okButton.HorizontalAlignment = HorizontalAlignment.Right;

            var stackPanel = new StackPanel();
            stackPanel.Children.Add(CreateTitle(title));
            stackPanel.Children.Add(messageText);
            stackPanel.Children.Add(okButton);

            Content = CreateCard(stackPanel);
        }

        private static void ParseAndAddInlines(TextBlock textBlock, string message)
        {
            string urlPattern = @"(https?://[^\s]+)";
            var matches = Regex.Matches(message, urlPattern);

            if (matches.Count == 0)
            {
                textBlock.Text = message;
                return;
            }

            var inlines = textBlock.Inlines ??= new InlineCollection();
            int lastIndex = 0;
            foreach (Match match in matches)
            {
                if (match.Index > lastIndex)
                    inlines.Add(new Run(message.Substring(lastIndex, match.Index - lastIndex)));

                inlines.Add(CreateHyperlink(match.Value));
                lastIndex = match.Index + match.Length;
            }

            if (lastIndex < message.Length)
                inlines.Add(new Run(message.Substring(lastIndex)));
        }

        // TextBlock inlines cannot take input, so the link is a clickable text block hosted inline.
        private static InlineUIContainer CreateHyperlink(string url)
        {
            var link = new TextBlock
            {
                Text = url,
                Foreground = Avalonia.Application.Current?.TryGetResource("MaterialHyperlinkBrush", null, out object? brush) == true
                    ? brush as IBrush
                    : Brushes.RoyalBlue,
                TextDecorations = TextDecorations.Underline,
                Cursor = new Cursor(StandardCursorType.Hand)
            };
            link.PointerReleased += (_, e) =>
            {
                UrlLauncher.Open(url);
                e.Handled = true;
            };
            return new InlineUIContainer(link) { BaselineAlignment = BaselineAlignment.TextBottom };
        }
    }
}
