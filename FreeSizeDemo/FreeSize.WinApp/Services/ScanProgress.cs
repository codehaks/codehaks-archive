namespace FreeSize.WinApp.Services;

/// <summary>
/// Represents progress information during a disk scan operation.
/// </summary>
public class ScanProgress
{
    /// <summary>
    /// Number of items (files and directories) scanned so far.
    /// </summary>
    public int ItemsScanned { get; set; }

    /// <summary>
    /// Total bytes scanned so far.
    /// </summary>
    public long BytesScanned { get; set; }

    /// <summary>
    /// Current path being scanned.
    /// </summary>
    public string? CurrentPath { get; set; }

    /// <summary>
    /// Number of errors encountered during scanning.
    /// </summary>
    public int ErrorCount { get; set; }
}
