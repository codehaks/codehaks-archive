using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FreeSize.WinApp.Models;

/// <summary>
/// Represents a file or directory in the file system with size and hierarchical information.
/// </summary>
public class FileSystemItem : INotifyPropertyChanged
{
    private bool _isExpanded;
    private long _size;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Name of the file or directory (without full path).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Full path to the file or directory.
    /// </summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>
    /// Size in bytes. For directories, this is the sum of all children.
    /// </summary>
    public long Size
    {
        get => _size;
        set
        {
            if (_size != value)
            {
                _size = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// True if this item represents a directory, false if it's a file.
    /// </summary>
    public bool IsDirectory { get; set; }

    /// <summary>
    /// Collection of child items (subdirectories and files).
    /// </summary>
    public ObservableCollection<FileSystemItem> Children { get; set; } = new();

    /// <summary>
    /// Reference to the parent item in the hierarchy.
    /// </summary>
    public FileSystemItem? Parent { get; set; }

    /// <summary>
    /// Indicates whether the TreeView node is expanded.
    /// </summary>
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded != value)
            {
                _isExpanded = value;
                OnPropertyChanged();
            }
        }
    }

    /// <summary>
    /// Indicates if this item represents an error state (e.g., access denied).
    /// </summary>
    public bool IsError { get; set; }

    /// <summary>
    /// Error message if IsError is true.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Number of files in this directory (direct children only).
    /// </summary>
    public int FileCount { get; set; }

    /// <summary>
    /// Number of subdirectories in this directory (direct children only).
    /// </summary>
    public int FolderCount { get; set; }

    /// <summary>
    /// Total number of files including all subdirectories.
    /// </summary>
    public int TotalFileCount { get; set; }

    /// <summary>
    /// Last modified date/time.
    /// </summary>
    public DateTime LastModified { get; set; }

    /// <summary>
    /// Gets an emoji icon indicator for the item type.
    /// </summary>
    public string ItemTypeIndicator
    {
        get
        {
            if (IsError)
                return "⚠️";
            return IsDirectory ? "📁" : "📄";
        }
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Recursively calculates the total size and file counts by summing all children.
    /// Updates the Size, TotalFileCount properties of this item.
    /// </summary>
    public void CalculateTotalSize()
    {
        if (!IsDirectory)
            return;

        long totalSize = 0;
        int totalFiles = 0;

        foreach (var child in Children)
        {
            if (child.IsDirectory)
            {
                child.CalculateTotalSize();
                totalFiles += child.TotalFileCount;
            }
            else
            {
                totalFiles++;
            }
            totalSize += child.Size;
        }
        
        Size = totalSize;
        TotalFileCount = totalFiles;
    }

    public override string ToString()
    {
        return $"{Name} ({Size:N0} bytes)";
    }
}
