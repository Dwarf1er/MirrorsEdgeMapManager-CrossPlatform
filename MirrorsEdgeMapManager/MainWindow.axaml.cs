using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using MirrorsEdgeMapManager.Helpers;
using MirrorsEdgeMapManager.Models;
using MirrorsEdgeMapManager.ViewModels;
using System.ComponentModel;

namespace MirrorsEdgeMapManager
{
    // Fork: the Avalonia counterpart of upstream's MainWindow.xaml.cs.
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();

            // Outside Windows, the game's Documents folder is inside the selected game's Wine prefix (see GameDocuments).
            // The view model sets the folder before it checks the Documents folder, both on startup and after a selection.
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

            DataContext = _viewModel;

            UnlockedConfigsChip.PointerPressed += UnlockedConfigsChip_PointerPressed;
            DependenciesChip.PointerPressed += DependenciesChip_PointerPressed;
            Loaded += Window_Loaded;
        }

        private static void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.GameInstallPath) && sender is MainViewModel viewModel)
                GameDocuments.GameInstallPath = viewModel.GameInstallPath;
        }

        private async void Window_Loaded(object? sender, RoutedEventArgs e)
        {
            Loaded -= Window_Loaded;
            await _viewModel.InitialiseAsync();
        }

        // As upstream, picking a map in a list shows its details. Clicking an already selected map again does nothing.
        private async void MapListView_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is MapViewModel map)
            {
                await _viewModel.SelectMapCommand.ExecuteAsync(map);
            }
        }

        private void SortCustomMapsDate_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Custom Maps", "Date"));
        }

        private void SortCustomMapsAlpha_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Custom Maps", "Alpha"));
        }

        private void SortTimeTrialsDate_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Custom Time Trials", "Date"));
        }

        private void SortTimeTrialsAlpha_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Custom Time Trials", "Alpha"));
        }

        private void SortStoryDate_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Story Experiences", "Date"));
        }

        private void SortStoryAlpha_Click(object? sender, RoutedEventArgs e)
        {
            _viewModel.SortMapsCommand.Execute(("Story Experiences", "Alpha"));
        }

        private async void UnlockedConfigsChip_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            await _viewModel.ToggleConfigPatchCommand.ExecuteAsync(null);
        }

        private async void DependenciesChip_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            await _viewModel.OpenDependenciesWindowCommand.ExecuteAsync(null);
        }
    }
}
