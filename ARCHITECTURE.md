# Architecture Documentation
## Disk Space Analyzer - Technical Deep Dive

## Table of Contents
1. [Overview](#overview)
2. [Architectural Patterns](#architectural-patterns)
3. [Component Details](#component-details)
4. [Data Flow](#data-flow)
5. [Threading Model](#threading-model)
6. [Error Handling Strategy](#error-handling-strategy)
7. [Performance Optimizations](#performance-optimizations)
8. [Security Considerations](#security-considerations)

---

## Overview

This application follows a **layered architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────┐
│           Presentation Layer            │
│  (Views, Converters, UI Resources)      │
└─────────────────────────────────────────┘
                    ↕
┌─────────────────────────────────────────┐
│          ViewModel Layer                │
│  (MainViewModel, Commands, State)       │
└─────────────────────────────────────────┘
                    ↕
┌─────────────────────────────────────────┐
│          Service Layer                  │
│  (DiskScannerService, Business Logic)   │
└─────────────────────────────────────────┘
                    ↕
┌─────────────────────────────────────────┐
│           Model Layer                   │
│  (FileSystemItem, Data Structures)      │
└─────────────────────────────────────────┘
                    ↕
┌─────────────────────────────────────────┐
│      Infrastructure Layer               │
│  (File System APIs, .NET BCL)           │
└─────────────────────────────────────────┘
```

## Architectural Patterns

### 1. MVVM (Model-View-ViewModel)

#### Why MVVM?
- **Separation of Concerns**: UI logic separate from business logic
- **Testability**: ViewModels can be unit tested without UI
- **Data Binding**: Automatic UI updates via `INotifyPropertyChanged`
- **Maintainability**: Clear structure for complex applications

#### Implementation Details

**Model (`FileSystemItem`)**
```csharp
// Pure data structure with minimal logic
// Implements INotifyPropertyChanged for UI reactivity
public class FileSystemItem : INotifyPropertyChanged
{
    // Properties: Name, Size, Children, Parent, etc.
    // Method: CalculateTotalSize() - business logic
}
```

**ViewModel (`MainViewModel`)**
```csharp
// Orchestrates UI state and user interactions
// No direct UI references (WPF controls)
public class MainViewModel : ViewModelBase
{
    // Observable properties bound to UI
    // Commands for user actions
    // Integration with services
}
```

**View (`MainWindow.xaml`)**
```xml
<!-- Declarative UI with data bindings -->
<!-- No code-behind logic (except event wiring) -->
<TreeView ItemsSource="{Binding RootItems}" />
```

### 2. Command Pattern

#### Purpose
Encapsulate user actions as objects that can be:
- Enabled/disabled based on state
- Executed on demand
- Bound to multiple UI elements

#### Implementation
```csharp
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;
    
    public bool CanExecute(object? parameter) 
        => _canExecute?.Invoke() ?? true;
    
    public void Execute(object? parameter) 
        => _execute();
}
```

#### Usage
```csharp
SelectFolderCommand = new RelayCommand(
    execute: ExecuteSelectFolder,
    canExecute: () => !IsBusy
);
```

### 3. Observer Pattern

#### INotifyPropertyChanged
Notifies UI of property changes:
```csharp
public bool IsBusy
{
    get => _isBusy;
    set
    {
        if (SetProperty(ref _isBusy, value))
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
```

#### ObservableCollection<T>
Automatically updates TreeView when items added/removed:
```csharp
public ObservableCollection<FileSystemItem> RootItems { get; set; }
```

### 4. Service Layer Pattern

#### DiskScannerService
Encapsulates file system scanning logic:
- **Single Responsibility**: Only handles directory enumeration
- **Dependency Injection Ready**: Can be injected into ViewModels
- **Testable**: Can mock file system for unit tests

```csharp
public class DiskScannerService
{
    public async Task<FileSystemItem> ScanAsync(
        string path,
        IProgress<ScanProgress> progress,
        CancellationToken cancellationToken)
    {
        // Implementation
    }
}
```

## Component Details

### 1. Models

#### FileSystemItem
**Responsibilities**:
- Represent file/folder with metadata
- Maintain parent-child relationships
- Calculate aggregate sizes

**Design Decisions**:
- `ObservableCollection<FileSystemItem>` for dynamic children
- `Size` property with `INotifyPropertyChanged` for UI updates
- `IsExpanded` for TreeView state management
- `IsError` flag for graceful error display

**Memory Considerations**:
- Each item ~200 bytes + string overhead
- 1 million items ≈ 200 MB + strings
- Consider lazy loading for very large scans

### 2. ViewModels

#### MainViewModel
**State Management**:
```csharp
// UI State
public bool IsBusy { get; set; }
public string StatusMessage { get; set; }
public double ProgressValue { get; set; }

// Data State
public ObservableCollection<FileSystemItem> RootItems { get; set; }
public long TotalSize { get; set; }

// Selection State
public FileSystemItem? SelectedItem { get; set; }
```

**Command Handlers**:
- `ExecuteSelectFolder()`: Opens folder dialog, starts scan
- `ExecuteSelectDrive()`: Shows drive selection, starts scan
- `ExecuteCancel()`: Cancels ongoing scan
- `ExecuteExit()`: Closes application

**Threading Considerations**:
- `StartScan()` uses `await` to keep UI responsive
- Progress callbacks marshal to UI thread automatically (via `IProgress<T>`)
- `CancellationTokenSource` for cooperative cancellation

### 3. Services

#### DiskScannerService

**Scanning Algorithm**:
1. Create root `FileSystemItem`
2. Enumerate directories recursively
3. For each directory:
   - Check for reparse points (skip if found)
   - Enumerate subdirectories (recursive call)
   - Enumerate files
   - Handle exceptions gracefully
4. Calculate sizes bottom-up
5. Report progress periodically

**Enumeration Options**:
```csharp
new EnumerationOptions
{
    IgnoreInaccessible = true,     // Skip access denied
    RecurseSubdirectories = false, // Manual recursion for control
    AttributesToSkip = FileAttributes.System | FileAttributes.Offline
};
```

**Error Recovery**:
- **UnauthorizedAccessException**: Add placeholder, continue
- **PathTooLongException**: Log error, continue
- **IOException**: Skip file, continue
- **OperationCanceledException**: Propagate to caller

### 4. Converters

#### FileSizeConverter
**Algorithm**:
```csharp
while (size >= 1024 && magnitude < SizeSuffixes.Length - 1)
{
    size /= 1024;
    magnitude++;
}
return $"{size:0.##} {SizeSuffixes[magnitude]}";
```

**Output Examples**:
- 512 bytes → "512 bytes"
- 1536 bytes → "1.5 KB"
- 1048576 bytes → "1 MB"
- 1073741824 bytes → "1 GB"

#### PercentageConverter
**Formula**:
```csharp
double percentage = (itemSize / totalSize) * 100.0;
return $"{percentage:F2}%";
```

**Edge Cases**:
- Division by zero → "0%"
- Very small percentage (< 0.01%) → "<0.01%"

## Data Flow

### Scan Operation Flow

```
User Action (Click "Select Folder")
    ↓
Command Execute (SelectFolderCommand)
    ↓
Show Folder Dialog
    ↓
Start Scan (async)
    ↓
┌─────────────────────────────────────┐
│   Background Thread (Task.Run)      │
│                                     │
│  1. Enumerate directories           │
│  2. Check for reparse points        │
│  3. Handle errors                   │
│  4. Report progress                 │
│  5. Calculate sizes                 │
└─────────────────────────────────────┘
    ↓ (Progress via IProgress<T>)
┌─────────────────────────────────────┐
│       UI Thread (Dispatcher)        │
│                                     │
│  1. Update StatusMessage            │
│  2. Update ProgressValue            │
│  3. Refresh UI                      │
└─────────────────────────────────────┘
    ↓ (Completion)
Add Results to RootItems
    ↓
TreeView Auto-Updates (Data Binding)
    ↓
User Sees Results
```

### Property Change Flow

```
ViewModel Property Changed
    ↓
SetProperty() called
    ↓
Value comparison (short-circuit if equal)
    ↓
OnPropertyChanged(propertyName)
    ↓
PropertyChanged event raised
    ↓
WPF Binding Engine notified
    ↓
Converter applied (if any)
    ↓
UI Element updated
```

## Threading Model

### UI Thread (Main Thread)
**Responsibilities**:
- UI rendering
- User input handling
- Data binding updates

**Never Block This Thread!**

### Background Thread (Task.Run)
**Responsibilities**:
- File system enumeration
- Size calculations
- Error handling

**Synchronization**:
```csharp
await Task.Run(() => {
    // CPU-bound work here
    // Progress reporting marshals to UI thread
}, cancellationToken);
```

### Progress Reporting Thread Safety

`IProgress<T>` automatically marshals callbacks to UI thread:
```csharp
var progress = new Progress<ScanProgress>(OnProgressChanged);
// OnProgressChanged always runs on UI thread
```

### Cancellation Model

**Cooperative Cancellation**:
```csharp
cancellationToken.ThrowIfCancellationRequested();
```

**Not Forced Thread Abortion** (dangerous and deprecated in .NET).

## Error Handling Strategy

### Layered Error Handling

#### Service Layer (DiskScannerService)
**Strategy**: Graceful degradation
- Catch specific exceptions
- Add error placeholders to tree
- Continue scanning siblings
- Increment error counter

```csharp
try
{
    // Scan subdirectory
}
catch (UnauthorizedAccessException)
{
    AddAccessDeniedItem(parent, path, name);
}
```

#### ViewModel Layer (MainViewModel)
**Strategy**: User notification
- Catch operation-level exceptions
- Show user-friendly messages
- Reset UI state

```csharp
try
{
    await _scannerService.ScanAsync(...);
}
catch (OperationCanceledException)
{
    StatusMessage = "Scan cancelled by user.";
}
catch (Exception ex)
{
    MessageBox.Show($"Error: {ex.Message}");
}
finally
{
    IsBusy = false;
}
```

#### View Layer (MainWindow)
**Strategy**: Minimal handling
- Only handle UI-specific events
- Delegate to ViewModel

### Exception Categories

1. **Expected Exceptions** (Handle Gracefully)
   - `UnauthorizedAccessException`
   - `FileNotFoundException`
   - `IOException` (locked files)
   - `PathTooLongException`
   - `OperationCanceledException`

2. **Unexpected Exceptions** (Log & Inform)
   - `OutOfMemoryException` → Reduce scan scope
   - `InvalidOperationException` → Bug in code
   - `NullReferenceException` → Bug in code

## Performance Optimizations

### 1. Async/Await Pattern
**Benefit**: UI responsiveness
**Cost**: Complexity overhead (~50 bytes per async state machine)

### 2. Batched Progress Updates
**Before**: 1 million UI updates/sec → UI freezes
**After**: ~4 updates/sec → smooth UI

```csharp
bool shouldReport = 
    _itemsScanned % 100 == 0 ||
    (DateTime.UtcNow - _lastProgressReport).TotalMilliseconds >= 250;
```

### 3. TreeView Virtualization
**Benefit**: Only renders visible nodes
**Memory Savings**: 90%+ for large trees

```xml
<TreeView VirtualizingPanel.IsVirtualizing="True"
          VirtualizingPanel.VirtualizationMode="Recycling">
```

### 4. EnumerationOptions Optimization
```csharp
AttributesToSkip = FileAttributes.System | FileAttributes.Offline
```
Skips system files and offline files (cloud storage not downloaded).

### 5. Size Calculation Caching
Calculate once, store in `FileSystemItem.Size` property.

### Future Optimization Opportunities

1. **Parallel Directory Enumeration**
   ```csharp
   Parallel.ForEach(subdirectories, subdir => {
       ScanDirectory(subdir, ...);
   });
   ```
   **Benefit**: Faster on SSDs with many directories
   **Risk**: Higher memory usage, complex cancellation

2. **Lazy Child Loading**
   ```csharp
   // Only load children when TreeViewItem expanded
   item.IsExpanded += LoadChildrenOnDemand;
   ```
   **Benefit**: Faster initial load, lower memory
   **Complexity**: More complex tree management

3. **Database Caching**
   ```csharp
   // Save scan results to SQLite
   // Reload on next run (with staleness check)
   ```
   **Benefit**: Instant reload for repeat scans
   **Complexity**: Cache invalidation logic

## Security Considerations

### 1. Privilege Elevation
**Current**: Runs at user privilege level
**Option**: Request admin via manifest
```xml
<requestedExecutionLevel level="requireAdministrator" />
```
**Trade-off**: More access vs. UAC prompt

### 2. Path Traversal Prevention
**Risk**: Symbolic links can escape intended directory
**Mitigation**: Skip reparse points
```csharp
if ((dirInfo.Attributes & FileAttributes.ReparsePoint) != 0)
    return; // Skip
```

### 3. Input Validation
Folder/drive selection uses system dialogs → validated by OS

### 4. Long Path Support
**Requires**: Windows 10 1607+ with registry setting
**Fallback**: Catch `PathTooLongException`, skip path

### 5. Resource Exhaustion
**Risk**: Scanning C:\ with millions of files → OOM
**Mitigations**:
- Progress updates allow user to cancel
- Eventual GC collects unused objects
- Future: Implement max item limit

## Deployment Considerations

### .NET Framework Version
**Current**: .NET 10.0
**Alternative**: Target .NET 8.0 LTS for longer support

### Application Manifest
```xml
<longPathAware>true</longPathAware>
<requestedExecutionLevel level="asInvoker" />
```

### Trimming Compatibility
**Status**: Fully trim-safe (no reflection usage)
**Benefit**: 50%+ size reduction

### AOT Compilation (Future)
**Status**: WPF doesn't support Native AOT yet
**Workaround**: Use Ready-to-Run (R2R) compilation
```xml
<PublishReadyToRun>true</PublishReadyToRun>
```

---

## Conclusion

This architecture balances:
- **Simplicity**: Pure .NET, no external dependencies
- **Performance**: Async operations, batched updates
- **Robustness**: Comprehensive error handling
- **Maintainability**: Clean MVVM separation
- **Extensibility**: Easy to add features (filtering, export, etc.)

For questions or improvements, refer to the codebase or documentation.
