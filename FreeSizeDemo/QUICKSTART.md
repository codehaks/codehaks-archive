# Quick Start Guide - Disk Space Analyzer

Get up and running in 5 minutes!

## Prerequisites

- Windows 10/11
- .NET 10.0 SDK (or later)
  - Download: https://dotnet.microsoft.com/download

## Quick Build & Run

### Option 1: Command Line (Fastest)

```bash
# Navigate to project directory
cd FreeSizeDemo/FreeSize.WinApp

# Run the application
dotnet run
```

### Option 2: Visual Studio 2022

1. Open `FreeSizeDemo.slnx`
2. Press **F5** (or click ▶️ Start)
3. Application launches automatically

### Option 3: Build Executable

```bash
# Build Release version
dotnet build -c Release

# Run the executable
./bin/Release/net10.0-windows/FreeSize.WinApp.exe
```

## First Use

### Analyze a Folder

1. Click **"📁 Select Folder"** button
2. Browse to any folder (e.g., `C:\Users\YourName\Documents`)
3. Click **OK**
4. Watch the real-time progress
5. Explore results in the TreeView

### Analyze a Drive

1. Click **"💾 Select Drive"** button
2. Confirm the drive selection (⚠️ This may take several minutes!)
3. Wait for scan completion
4. Browse the hierarchical results

### Cancel a Scan

- Click **"❌ Cancel"** button, or
- Press **Esc** key

## Understanding the Results

### TreeView Columns

| Column | Description | Example |
|--------|-------------|---------|
| **Icon** | Type indicator | 📁 = Folder, 📄 = File, ⚠️ = Error |
| **Name** | Item name | `Documents`, `report.pdf` |
| **Size** | Total size | `1.5 GB`, `250 KB` |
| **Percentage** | % of total | `15.3%`, `0.02%` |

### Special Items

- **[Access Denied: FolderName]** - No permission to read
- **[Symbolic Link - Skipped]** - Link skipped to prevent loops
- **[Error: FileName]** - File couldn't be read (locked, etc.)

## Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Ctrl+O` | Select Folder |
| `Ctrl+D` | Select Drive |
| `Esc` | Cancel Scan |
| `Alt+F4` | Exit Application |

## Tips & Best Practices

### ✅ DO

- Start with small folders to test
- Cancel scans if they're taking too long
- Use on local drives for best performance
- Run as Administrator to access system folders

### ❌ DON'T

- Scan network drives (very slow)
- Scan cloud storage folders (inconsistent results)
- Run multiple scans simultaneously
- Interrupt the app while scanning (use Cancel instead)

## Common Issues

### Issue: "Access Denied" errors everywhere

**Solution**: Run as Administrator
1. Right-click `FreeSize.WinApp.exe`
2. Select "Run as administrator"
3. Accept UAC prompt

### Issue: Application doesn't start

**Solution**: Install .NET Runtime
```bash
# Check if .NET is installed
dotnet --version

# If not installed, download from:
# https://dotnet.microsoft.com/download
```

### Issue: UI freezes during scan

**Solution**: This is a bug! The scan should be async. Please report the issue with:
- Folder path being scanned
- Number of items processed
- Windows version

### Issue: Scan is very slow

**Expected behavior** for:
- Network drives (use local drives instead)
- Folders with millions of files (consider smaller scope)
- Mechanical hard drives (SSDs are much faster)

**Unexpected behavior** - May indicate:
- Antivirus scanning each file
- Disk errors (run `chkdsk`)
- Memory pressure (close other apps)

## Performance Expectations

| Folder Size | Expected Time | Notes |
|-------------|---------------|-------|
| ~1,000 files | < 1 second | Nearly instant |
| ~10,000 files | 2-5 seconds | Very fast |
| ~100,000 files | 30-60 seconds | Coffee break ☕ |
| ~1,000,000 files | 5-15 minutes | Lunch break 🍔 |

*Times vary based on hardware and folder structure.*

## Example Use Cases

### 1. Find Large Files in Documents
```
1. Select Folder → C:\Users\YourName\Documents
2. Wait for scan
3. Sort by size (largest folders at top)
4. Identify space hogs
```

### 2. Analyze USB Drive Before Cleanup
```
1. Insert USB drive (e.g., E:\)
2. Select Drive → E:\
3. Review percentage column
4. Delete unnecessary files manually
```

### 3. Check Windows Folder Size
```
1. Run as Administrator
2. Select Folder → C:\Windows
3. Review subfolder sizes
4. Identify update cache, logs, etc.
```

## Building for Distribution

### Create Portable Executable

```bash
# Self-contained (no .NET required on target machine)
dotnet publish -c Release -r win-x64 --self-contained

# Output location:
# ./bin/Release/net10.0-windows/win-x64/publish/

# Copy the entire publish folder to target machine
```

### Create Single-File Executable

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true

# Output:
# ./bin/Release/net10.0-windows/win-x64/publish/FreeSize.WinApp.exe
# (Single ~100 MB file, fully portable)
```

## Next Steps

- Read [README.md](README.md) for full documentation
- Read [ARCHITECTURE.md](ARCHITECTURE.md) for technical details
- Customize the UI in `MainWindow.xaml`
- Add features in `MainViewModel.cs`

## Support

For issues or questions:
1. Check [README.md](README.md) troubleshooting section
2. Review [ARCHITECTURE.md](ARCHITECTURE.md) for technical insights
3. Examine source code (it's well-commented!)

---

**Happy Analyzing! 🚀**

