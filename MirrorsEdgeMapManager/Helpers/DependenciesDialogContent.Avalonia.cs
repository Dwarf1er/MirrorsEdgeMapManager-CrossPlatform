using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Material.Icons;
using Material.Icons.Avalonia;
using MirrorsEdgeMapManager.ViewModels;

namespace MirrorsEdgeMapManager.Helpers
{
    // Fork: the Avalonia counterpart of upstream's Helpers/DependenciesDialogContent.cs, laid out the same way.
    public class DependenciesDialogContent : DialogContent
    {
        private static readonly IBrush InstalledBrush = new SolidColorBrush(Color.FromRgb(46, 125, 50));
        private static readonly IBrush MissingBrush = new SolidColorBrush(Color.FromRgb(198, 40, 40));
        private static readonly IBrush InfoIconBrush = new SolidColorBrush(Color.FromRgb(96, 96, 96));

        private readonly MainViewModel _viewModel;
        private TextBlock _customMapMenuModStatus = null!;
        private TextBlock _commonAssetsStatus = null!;
        private TextBlock _shaderCacheStatus = null!;
        private Button _menuModInstallButton = null!;
        private Button _commonAssetsButton = null!;
        private Button _shaderCacheButton = null!;
        private RadioButton _menuModStandardRadio = null!;
        private RadioButton _menuModTweaksUIRadio = null!;
        private readonly ProgressBar _progressBar;
        private readonly TextBlock _progressText;

        public DependenciesDialogContent(MainViewModel viewModel)
        {
            _viewModel = viewModel;

            var mainStack = new StackPanel();

            var titlePanel = new DockPanel { Margin = new Thickness(0, 0, 0, 20) };

            var closeButton = new Button
            {
                Content = new MaterialIcon { Kind = MaterialIconKind.Close, Width = 20, Height = 20 },
                Theme = FindTheme("MaterialIconButton"),
                HorizontalAlignment = HorizontalAlignment.Right
            };
            closeButton.Click += (_, _) => Close(null);
            DockPanel.SetDock(closeButton, Dock.Right);
            titlePanel.Children.Add(closeButton);

            var title = new TextBlock
            {
                Text = "Install MEMM Dependencies",
                FontSize = 18,
                FontWeight = FontWeight.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };
            titlePanel.Children.Add(title);

            mainStack.Children.Add(titlePanel);

            mainStack.Children.Add(CreateMenuModSection());

            mainStack.Children.Add(CreateDependencyRow(
                "Common Assets",
                "Recommended",
                "Common assets containing shared textures, materials, and other resources used by multiple custom maps.\n\n" +
                "While not strictly required, many custom maps depend on these assets and won't work properly without them.",
                out _commonAssetsStatus,
                out _commonAssetsButton,
                () => InstallDependencyAsync("CommonAssets")));

            mainStack.Children.Add(CreateDependencyRow(
                "Shader Cache",
                "Recommended",
                "Precompiled shader cache which significantly reduces loading times and\n" +
                "prevents stuttering/crashing when playing custom maps for the first time.",
                out _shaderCacheStatus,
                out _shaderCacheButton,
                () => InstallDependencyAsync("ShaderCache")));

            var progressStack = new StackPanel { Margin = new Thickness(0, 20, 0, 0) };

            _progressText = new TextBlock
            {
                Text = "",
                FontSize = 13,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 0, 0, 5)
            };
            progressStack.Children.Add(_progressText);

            _progressBar = new ProgressBar
            {
                Height = 6,
                MinHeight = 6,
                Maximum = 100,
                IsVisible = false
            };
            progressStack.Children.Add(_progressBar);

            mainStack.Children.Add(progressStack);

            Content = CreateCard(mainStack, minWidth: 500, maxWidth: 600);

            UpdateStatusDisplay();
            SetButtonsEnabled(true);
        }

        private Grid CreateDependencyRow(
            string title,
            string subtitle,
            string infoTooltip,
            out TextBlock statusText,
            out Button installButton,
            Func<Task> onInstall)
        {
            var grid = new Grid
            {
                Margin = new Thickness(0, 0, 0, 15),
                ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto,Auto")
            };

            var infoStack = new StackPanel();
            Grid.SetColumn(infoStack, 0);
            infoStack.Children.Add(new TextBlock { Text = title, FontWeight = FontWeight.SemiBold, FontSize = 13 });
            infoStack.Children.Add(new TextBlock { Text = subtitle, FontSize = 12, Opacity = 0.7 });
            grid.Children.Add(infoStack);

            statusText = new TextBlock
            {
                Text = "Checking...",
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(10, 0, 10, 0)
            };
            Grid.SetColumn(statusText, 1);
            grid.Children.Add(statusText);

            var infoIcon = CreateInfoIcon(infoTooltip);
            Grid.SetColumn(infoIcon, 2);
            grid.Children.Add(infoIcon);

            installButton = new Button
            {
                Content = "Install",
                FontSize = 13,
                Width = 80,
                HorizontalContentAlignment = HorizontalAlignment.Center
            };
            installButton.Click += async (_, _) => await onInstall();
            Grid.SetColumn(installButton, 3);
            grid.Children.Add(installButton);

            return grid;
        }

        private Border CreateMenuModSection()
        {
            var section = new Border
            {
                BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 15),
                Background = new SolidColorBrush(Color.FromRgb(250, 250, 250))
            };

            var mainStack = new StackPanel();

            var headerGrid = new Grid
            {
                Margin = new Thickness(0, 0, 0, 10),
                ColumnDefinitions = new ColumnDefinitions("*,Auto")
            };

            var headerStack = new StackPanel();
            headerStack.Children.Add(new TextBlock { Text = "Custom Map Menu Mod", FontWeight = FontWeight.SemiBold, FontSize = 14 });
            headerStack.Children.Add(new TextBlock
            {
                Text = "Required - Choose one variant",
                FontSize = 12,
                Opacity = 0.7,
                Foreground = MissingBrush
            });
            Grid.SetColumn(headerStack, 0);
            headerGrid.Children.Add(headerStack);

            _customMapMenuModStatus = new TextBlock { FontSize = 13, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(_customMapMenuModStatus, 1);
            headerGrid.Children.Add(_customMapMenuModStatus);

            mainStack.Children.Add(headerGrid);

            var optionsStack = new StackPanel { Margin = new Thickness(0, 5, 0, 10) };

            _menuModStandardRadio = new RadioButton
            {
                Content = "Standard",
                FontSize = 13,
                GroupName = "MenuModVariant",
                Margin = new Thickness(0, 0, 0, 5)
            };
            optionsStack.Children.Add(_menuModStandardRadio);

            var tweaksUIStack = new StackPanel();
            _menuModTweaksUIRadio = new RadioButton
            {
                Content = "Tweaks Scripts UI",
                FontSize = 13,
                GroupName = "MenuModVariant"
            };
            tweaksUIStack.Children.Add(_menuModTweaksUIRadio);
            tweaksUIStack.Children.Add(new TextBlock
            {
                Text = "Includes the Tweaks Scripts UI interface",
                FontSize = 11,
                Opacity = 0.6,
                Margin = new Thickness(20, 2, 0, 0)
            });
            optionsStack.Children.Add(tweaksUIStack);

            mainStack.Children.Add(optionsStack);

            var installStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            installStack.Children.Add(CreateInfoIcon(
                "The Custom Map Menu Mod adds support for custom maps and time trials in Mirror's Edge.\n\n" +
                "The Tweaks Scripts UI variant includes menu buttons for interacting with Tweaks Scripts, if installed."));

            _menuModInstallButton = new Button
            {
                Content = "Install Selected Variant",
                FontSize = 13
            };
            _menuModInstallButton.Click += async (_, _) =>
            {
                var dependencyType = _menuModTweaksUIRadio.IsChecked == true
                    ? "CustomMapMenuModTweaksUI"
                    : "CustomMapMenuMod";
                await InstallDependencyAsync(dependencyType);
            };
            installStack.Children.Add(_menuModInstallButton);

            mainStack.Children.Add(installStack);

            section.Child = mainStack;
            return section;
        }

        private static MaterialIcon CreateInfoIcon(string tooltip)
        {
            var icon = new MaterialIcon
            {
                Kind = MaterialIconKind.Information,
                Width = 18,
                Height = 18,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0),
                Foreground = InfoIconBrush,
                Background = Brushes.Transparent
            };
            ToolTip.SetTip(icon, tooltip);
            return icon;
        }

        private void UpdateStatusDisplay()
        {
            var status = _viewModel.GetDependencyStatus();

            if (status.CustomMapMenuModInstalled)
            {
                var variant = status.IsTweaksUIVariant ? "Tweaks UI" : "Standard";
                _customMapMenuModStatus.Text = $"Installed ({variant})";
                _customMapMenuModStatus.Foreground = InstalledBrush;

                _menuModTweaksUIRadio.IsChecked = status.IsTweaksUIVariant;
                _menuModStandardRadio.IsChecked = !status.IsTweaksUIVariant;
            }
            else
            {
                _customMapMenuModStatus.Text = "Not installed";
                _customMapMenuModStatus.Foreground = MissingBrush;

                _menuModStandardRadio.IsChecked = true;
                _menuModTweaksUIRadio.IsChecked = false;
            }

            _commonAssetsStatus.Text = status.CommonAssetsInstalled ? "Installed" : "Not installed";
            _commonAssetsStatus.Foreground = status.CommonAssetsInstalled ? InstalledBrush : MissingBrush;

            _shaderCacheStatus.Text = status.ShaderCacheInstalled ? "Installed" : "Not installed";
            _shaderCacheStatus.Foreground = status.ShaderCacheInstalled ? InstalledBrush : MissingBrush;
        }

        private async Task InstallDependencyAsync(string dependencyType)
        {
            if (_viewModel.IsMemmDisabled)
                return;

            SetButtonsEnabled(false);
            _progressBar.IsVisible = true;
            _progressBar.Value = 0;

            var progress = new Progress<(int percentage, string status)>(p =>
            {
                UiThread.Invoke(() =>
                {
                    _progressBar.Value = p.percentage;
                    _progressText.Text = p.status;
                });
            });

            try
            {
                await _viewModel.InstallDependencyAsync(dependencyType, progress);
            }
            finally
            {
                UiThread.Invoke(() =>
                {
                    _progressBar.IsVisible = false;
                    _progressText.Text = "";
                    SetButtonsEnabled(true);
                    UpdateStatusDisplay();
                });
            }
        }

        private void SetButtonsEnabled(bool enabled)
        {
            var canInteract = enabled && !_viewModel.IsMemmDisabled;
            _menuModInstallButton.IsEnabled = canInteract;
            _commonAssetsButton.IsEnabled = canInteract;
            _shaderCacheButton.IsEnabled = canInteract;
            _menuModStandardRadio.IsEnabled = canInteract;
            _menuModTweaksUIRadio.IsEnabled = canInteract;
        }
    }
}
