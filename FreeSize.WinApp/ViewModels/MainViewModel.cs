using FreeSize.WinApp.Models;
using FreeSize.WinApp.Services;
using FreeSize.WinApp.ViewModels.Base;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using MessageBox = System.Windows.MessageBox;

namespace FreeSize.WinApp.ViewModels;

/// <summary>
/// Main view model for the disk space analyzer application.
/// </summary>
public class MainViewModel : ViewModelBase
{
    private readonly DiskScannerService _scannerService;
    private CancellationTokenSource? _cancellationTokenSource;

    private ObservableCollection<FileSystemItem> _rootItems = new();
    private FileSystemItem? _selectedItem;
    private string _statusMessage = "Ready";
    private double _progressValue;
    private bool _isBusy;
    private long _totalSize;

    public MainViewModel()
    {
        _scannerService = new DiskScannerService();

        SelectFolderCommand = new RelayCommand(ExecuteSelectFolder, () => !IsBusy);
        SelectDriveCommand = new RelayCommand(ExecuteSelectDrive, () => !IsBusy);
        CancelCommand = new RelayCommand(ExecuteCancel, () => IsBusy);
        ExitCommand = new RelayCommand(ExecuteExit);
    }

    #region Properties

    /// <summary>
    /// Collection of root items to display in the TreeView.
    /// </summary>
    public ObservableCollection<FileSystemItem> RootItems
    {
        get => _rootItems;
        set => SetProperty(ref _rootItems, value);
    }

    /// <summary>
    /// Currently selected item in the TreeView.
    /// </summary>
    public FileSystemItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    /// <summary>
    /// Status message to display in the status bar.
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Progress value (0-100) for the progress bar.
    /// </summary>
    public double ProgressValue
    {
        get => _progressValue;
        set => SetProperty(ref _progressValue, value);
    }

    /// <summary>
    /// Indicates if a scan operation is currently in progress.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                // Update command states when IsBusy changes
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    /// <summary>
    /// Total size in bytes of the scanned structure.
    /// </summary>
    public long TotalSize
    {
        get => _totalSize;
        set => SetProperty(ref _totalSize, value);
    }

    #endregion

    #region Commands

    public ICommand SelectFolderCommand { get; }
    public ICommand SelectDriveCommand { get; }
    public ICommand CancelCommand { get; }
    public ICommand ExitCommand { get; }

    #endregion

    #region Command Implementations

    private void ExecuteSelectFolder()
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog
        {
            Description = "Select a folder to analyze",
            ShowNewFolderButton = false,
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            StartScan(dialog.SelectedPath);
        }
    }

    private void ExecuteSelectDrive()
    {
        var drives = DriveInfo.GetDrives()
            .Where(d => d.IsReady && d.DriveType != DriveType.Network)
            .ToList();

        if (drives.Count == 0)
        {
            MessageBox.Show("No available drives found.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        // Create a simple selection dialog
        var driveList = string.Join("\n", drives.Select((d, i) => $"{i + 1}. {d.Name} ({d.VolumeLabel}) - {d.DriveType}"));
        var message = $"Available Drives:\n\n{driveList}\n\nEnter the number of the drive to scan:";

        // For simplicity, we'll use the first drive or let user manually select
        // In a production app, you'd create a custom dialog
        var result = MessageBox.Show(
            $"Scan drive {drives[0].Name} ({drives[0].VolumeLabel})?\n\nNote: Scanning entire drives can take a long time.",
            "Confirm Drive Scan",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            StartScan(drives[0].RootDirectory.FullName);
        }
    }

    private void ExecuteCancel()
    {
        _cancellationTokenSource?.Cancel();
        StatusMessage = "Cancelling...";
    }

    private void ExecuteExit()
    {
        System.Windows.Application.Current.Shutdown();
    }

    #endregion

    #region Scanning Logic

    private async void StartScan(string path)
    {
        if (IsBusy)
            return;

        // Clear previous results
        RootItems.Clear();
        SelectedItem = null;
        TotalSize = 0;
        ProgressValue = 0;

        IsBusy = true;
        _cancellationTokenSource = new CancellationTokenSource();

        var progress = new Progress<ScanProgress>(OnProgressChanged);
        StatusMessage = $"Scanning {path}...";

        try
        {
            var rootItem = await _scannerService.ScanAsync(path, progress, _cancellationTokenSource.Token);

            // Add to UI
            RootItems.Add(rootItem);
            TotalSize = rootItem.Size;

            // Expand the root item
            rootItem.IsExpanded = true;

            StatusMessage = $"Scan completed. Total: {FormatSize(TotalSize)} in {rootItem.Children.Count:N0} items";
            ProgressValue = 100;
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Scan cancelled by user.";
            ProgressValue = 0;
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            MessageBox.Show($"An error occurred during scanning:\n\n{ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            ProgressValue = 0;
        }
        finally
        {
            IsBusy = false;
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    private void OnProgressChanged(ScanProgress progress)
    {
        // Update status message
        var errors = progress.ErrorCount > 0 ? $", {progress.ErrorCount} errors" : "";
        StatusMessage = $"Scanned {progress.ItemsScanned:N0} items ({FormatSize(progress.BytesScanned)}){errors}...";

        // Update progress bar (indeterminate style since we don't know total count in advance)
        // We'll just pulse it
        ProgressValue = (ProgressValue + 5) % 100;
    }

    private string FormatSize(long bytes)
    {
        string[] suffixes = { "bytes", "KB", "MB", "GB", "TB" };
        int magnitude = 0;
        double size = bytes;

        while (size >= 1024 && magnitude < suffixes.Length - 1)
        {
            size /= 1024;
            magnitude++;
        }

        string format = magnitude == 0 ? "0" : "0.##";
        return $"{size.ToString(format)} {suffixes[magnitude]}";
    }

    #endregion
}
