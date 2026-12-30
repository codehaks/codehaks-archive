using FreeSize.WinApp.Models;
using System.IO;

namespace FreeSize.WinApp.Services;

/// <summary>
/// Service for scanning directories and calculating disk space usage.
/// </summary>
public class DiskScannerService
{
    private int _itemsScanned;
    private long _bytesScanned;
    private int _errorCount;
    private DateTime _lastProgressReport = DateTime.MinValue;
    private const int ProgressReportInterval = 100; // Report progress every N items
    private const int ProgressReportTimeMs = 250; // Or every 250ms

    /// <summary>
    /// Scans a directory or drive asynchronously and returns a hierarchical structure.
    /// </summary>
    /// <param name="path">The path to scan (drive or folder).</param>
    /// <param name="progress">Progress reporter for UI updates.</param>
    /// <param name="cancellationToken">Cancellation token to stop the operation.</param>
    /// <returns>A FileSystemItem representing the root of the scanned structure.</returns>
    public async Task<FileSystemItem> ScanAsync(
        string path,
        IProgress<ScanProgress>? progress,
        CancellationToken cancellationToken)
    {
        _itemsScanned = 0;
        _bytesScanned = 0;
        _errorCount = 0;
        _lastProgressReport = DateTime.UtcNow;

        return await Task.Run(() =>
        {
            var rootItem = ScanDirectory(path, null, progress, cancellationToken);
            
            // Final calculation of sizes
            rootItem.CalculateTotalSize();
            
            // Final progress report
            ReportProgress(progress, path, force: true);
            
            return rootItem;
        }, cancellationToken);
    }

    private FileSystemItem ScanDirectory(
        string path,
        FileSystemItem? parent,
        IProgress<ScanProgress>? progress,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var dirInfo = new DirectoryInfo(path);
        var item = new FileSystemItem
        {
            Name = string.IsNullOrEmpty(dirInfo.Name) ? dirInfo.FullName : dirInfo.Name,
            FullPath = dirInfo.FullName,
            IsDirectory = true,
            Parent = parent,
            LastModified = dirInfo.LastWriteTime
        };

        _itemsScanned++;
        ReportProgress(progress, path);

        try
        {
            // Check if this is a reparse point (symlink, junction, etc.)
            if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                // Skip reparse points to avoid infinite loops and double-counting
                item.Children.Add(new FileSystemItem
                {
                    Name = "[Symbolic Link - Skipped]",
                    FullPath = path,
                    IsDirectory = false,
                    IsError = true,
                    ErrorMessage = "Symbolic link or junction point skipped to prevent loops",
                    Parent = item
                });
                return item;
            }

            var enumerationOptions = new EnumerationOptions
            {
                IgnoreInaccessible = true,
                RecurseSubdirectories = false,
                AttributesToSkip = FileAttributes.System | FileAttributes.Offline
            };

            // Scan subdirectories
            int folderCount = 0;
            try
            {
                foreach (var subDir in dirInfo.EnumerateDirectories("*", enumerationOptions))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        var childItem = ScanDirectory(subDir.FullName, item, progress, cancellationToken);
                        item.Children.Add(childItem);
                        folderCount++;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        AddAccessDeniedItem(item, subDir.FullName, subDir.Name);
                    }
                    catch (PathTooLongException)
                    {
                        AddErrorItem(item, subDir.FullName, subDir.Name, "Path too long");
                    }
                    catch (IOException ex)
                    {
                        AddErrorItem(item, subDir.FullName, subDir.Name, $"IO Error: {ex.Message}");
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                AddAccessDeniedItem(item, path, "[Subdirectories]");
            }
            catch (Exception ex)
            {
                AddErrorItem(item, path, "[Subdirectories]", ex.Message);
            }
            
            item.FolderCount = folderCount;

            // Scan files
            int fileCount = 0;
            try
            {
                foreach (var file in dirInfo.EnumerateFiles("*", enumerationOptions))
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    try
                    {
                        // Skip reparse points at file level too
                        if ((file.Attributes & FileAttributes.ReparsePoint) != 0)
                            continue;

                        var fileItem = new FileSystemItem
                        {
                            Name = file.Name,
                            FullPath = file.FullName,
                            IsDirectory = false,
                            Size = file.Length,
                            Parent = item,
                            LastModified = file.LastWriteTime
                        };

                        item.Children.Add(fileItem);
                        _itemsScanned++;
                        _bytesScanned += file.Length;
                        fileCount++;
                        
                        ReportProgress(progress, file.FullName);
                    }
                    catch (UnauthorizedAccessException)
                    {
                        AddAccessDeniedItem(item, file.FullName, file.Name);
                    }
                    catch (FileNotFoundException)
                    {
                        // File might have been deleted during scan, skip it
                    }
                    catch (IOException)
                    {
                        // File might be locked, skip it
                        AddErrorItem(item, file.FullName, file.Name, "File locked or inaccessible");
                    }
                    catch (Exception ex)
                    {
                        AddErrorItem(item, file.FullName, file.Name, ex.Message);
                    }
                }
            }
            catch (UnauthorizedAccessException)
            {
                AddAccessDeniedItem(item, path, "[Files]");
            }
            catch (Exception ex)
            {
                AddErrorItem(item, path, "[Files]", ex.Message);
            }
            
            item.FileCount = fileCount;
        }
        catch (UnauthorizedAccessException)
        {
            AddAccessDeniedItem(item, path, "[Access Denied]");
        }
        catch (Exception ex)
        {
            AddErrorItem(item, path, "[Error]", ex.Message);
        }

        return item;
    }

    private void AddAccessDeniedItem(FileSystemItem parent, string fullPath, string name)
    {
        parent.Children.Add(new FileSystemItem
        {
            Name = $"[Access Denied: {name}]",
            FullPath = fullPath,
            IsDirectory = false,
            IsError = true,
            ErrorMessage = "Access denied",
            Parent = parent
        });
        _errorCount++;
        _itemsScanned++;
    }

    private void AddErrorItem(FileSystemItem parent, string fullPath, string name, string errorMessage)
    {
        parent.Children.Add(new FileSystemItem
        {
            Name = $"[Error: {name}]",
            FullPath = fullPath,
            IsDirectory = false,
            IsError = true,
            ErrorMessage = errorMessage,
            Parent = parent
        });
        _errorCount++;
        _itemsScanned++;
    }

    private void ReportProgress(IProgress<ScanProgress>? progress, string currentPath, bool force = false)
    {
        if (progress == null)
            return;

        // Report progress every N items or every X milliseconds
        bool shouldReport = force ||
                          _itemsScanned % ProgressReportInterval == 0 ||
                          (DateTime.UtcNow - _lastProgressReport).TotalMilliseconds >= ProgressReportTimeMs;

        if (shouldReport)
        {
            progress.Report(new ScanProgress
            {
                ItemsScanned = _itemsScanned,
                BytesScanned = _bytesScanned,
                CurrentPath = currentPath,
                ErrorCount = _errorCount
            });
            _lastProgressReport = DateTime.UtcNow;
        }
    }
}
