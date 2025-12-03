using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FreeSize.WinApp.ViewModels;
using FreeSize.WinApp.Models;

namespace FreeSize.WinApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        
        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        // Add keyboard shortcuts
        CommandBindings.Add(new CommandBinding(
            ApplicationCommands.Open,
            (s, e) => _viewModel.SelectFolderCommand.Execute(null)));

        InputBindings.Add(new KeyBinding(
            _viewModel.SelectFolderCommand,
            Key.O,
            ModifierKeys.Control));

        InputBindings.Add(new KeyBinding(
            _viewModel.SelectDriveCommand,
            Key.D,
            ModifierKeys.Control));

        InputBindings.Add(new KeyBinding(
            _viewModel.CancelCommand,
            Key.Escape,
            ModifierKeys.None));
    }

    private void FileTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is FileSystemItem item)
        {
            _viewModel.SelectedItem = item;
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.MessageBox.Show(
            "Disk Space Analyzer v1.0\n\n" +
            "A production-ready WPF application for analyzing disk space usage.\n\n" +
            "Features:\n" +
            "• Recursive directory scanning\n" +
            "• Real-time progress reporting\n" +
            "• Cancellation support\n" +
            "• Handles access denied, symbolic links, and long paths\n" +
            "• Hierarchical TreeView visualization\n\n" +
            "Built with .NET and WPF using MVVM architecture.",
            "About Disk Space Analyzer",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}