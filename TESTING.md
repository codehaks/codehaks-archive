# Testing Guide

This document outlines the testing strategy and manual test cases for the Disk Space Analyzer application.

## Testing Strategy

### 1. Unit Testing (Recommended for Production)

**FileSystemItem Tests**
- Size aggregation from children
- Parent-child relationships
- Property change notifications
- Observable collection updates

**DiskScannerService Tests**
- Mock file system for predictable results
- Progress reporting frequency
- Cancellation behavior
- Error handling for each edge case

**ViewModels Tests**
- Command execution logic
- Property change notifications
- State transitions (busy/ready)
- Error handling in async operations

### 2. Integration Testing

Test the interaction between components:
- ViewModel + Service integration
- Progress reporting through entire stack
- Cancellation propagation
- UI updates from background threads

### 3. Manual Testing

Essential manual tests before deployment:

## Manual Test Cases

### Test Case 1: Small Folder Scan
**Objective**: Verify basic scanning functionality

**Steps**:
1. Launch the application
2. Create a test folder with ~50 files in multiple subdirectories
3. Click "Select Folder" and choose the test folder
4. Wait for scan to complete

**Expected Results**:
- TreeView displays all files and folders
- Sizes are calculated correctly
- Percentages add up to 100%
- No errors in status bar

**Status**: ☐ Pass ☐ Fail

---

### Test Case 2: Large Drive Scan
**Objective**: Test performance with large datasets

**Steps**:
1. Click "Select Drive" and choose a drive with significant data
2. Observe progress bar and status messages
3. Wait for scan to complete (may take several minutes)

**Expected Results**:
- Application remains responsive
- Progress updates appear regularly
- Memory usage remains stable
- Scan completes successfully
- All major folders appear in tree

**Status**: ☐ Pass ☐ Fail

---

### Test Case 3: Cancellation Support
**Objective**: Verify scan can be cancelled

**Steps**:
1. Start scanning a large drive
2. After a few seconds, press `Esc` or click "Cancel"

**Expected Results**:
- Status message shows "Cancelling..." then "Scan cancelled by user"
- Partial results are displayed
- UI returns to ready state
- No exceptions or crashes

**Status**: ☐ Pass ☐ Fail

---

### Test Case 4: Access Denied Folders
**Objective**: Handle permission errors gracefully

**Steps**:
1. Select a folder that contains system directories (e.g., C:\Windows)
2. Start the scan

**Expected Results**:
- Inaccessible folders marked with "[Access Denied]"
- Scan continues with accessible folders
- No application crashes
- Error messages logged but don't interrupt scan

**Status**: ☐ Pass ☐ Fail

---

### Test Case 5: Symbolic Links
**Objective**: Prevent infinite loops from symlinks

**Steps**:
1. Create a folder with a symbolic link that points to a parent directory
2. Scan the folder

**Expected Results**:
- Symbolic link is skipped (not followed)
- No infinite loop occurs
- Scan completes normally
- Files are not double-counted

**Status**: ☐ Pass ☐ Fail

---

### Test Case 6: Long Paths
**Objective**: Handle paths exceeding 260 characters

**Steps**:
1. Create a deeply nested folder structure with long names
2. Ensure total path length exceeds 260 characters
3. Scan the parent folder

**Expected Results**:
- Long paths are handled correctly (with manifest support)
- Files in deep folders are counted
- No PathTooLongException crashes
- Errors are logged if some paths fail

**Status**: ☐ Pass ☐ Fail

---

### Test Case 7: Locked Files
**Objective**: Handle files that are in use

**Steps**:
1. Open a large file in another application (e.g., a video or database)
2. Scan the folder containing the locked file

**Expected Results**:
- Locked file is skipped or size is still retrieved
- No IOException crashes
- Scan continues with other files
- Warning logged if access fails

**Status**: ☐ Pass ☐ Fail

---

### Test Case 8: Network Drive
**Objective**: Test scanning over network

**Steps**:
1. Map a network drive or UNC path
2. Scan the network location

**Expected Results**:
- Scanning works but may be slower
- Progress updates continue
- Network timeouts don't crash app
- Can cancel long network operations

**Status**: ☐ Pass ☐ Fail

---

### Test Case 9: Unicode File Names
**Objective**: Handle international characters

**Steps**:
1. Create files/folders with Unicode characters (Chinese, Arabic, Emoji, etc.)
2. Scan the folder

**Expected Results**:
- All file names display correctly
- No encoding issues
- Sizes calculated properly
- Tree navigation works

**Status**: ☐ Pass ☐ Fail

---

### Test Case 10: Empty Folder
**Objective**: Handle edge case of empty directory

**Steps**:
1. Create an empty folder
2. Scan the folder

**Expected Results**:
- Folder appears in tree
- Size shows as 0 B
- Percentage shows as 0% or N/A
- No errors occur

**Status**: ☐ Pass ☐ Fail

---

### Test Case 11: Keyboard Shortcuts
**Objective**: Verify all keyboard shortcuts work

**Steps**:
1. Press `Ctrl+O` to open folder dialog
2. Press `Ctrl+D` to open drive dialog
3. Start a scan
4. Press `Esc` to cancel

**Expected Results**:
- All shortcuts execute corresponding commands
- Shortcuts only work when enabled (not during scan for folder/drive)
- No conflicts with system shortcuts

**Status**: ☐ Pass ☐ Fail

---

### Test Case 12: Multiple Scans
**Objective**: Verify app can run multiple scans in sequence

**Steps**:
1. Scan a folder
2. Wait for completion
3. Scan a different folder
4. Repeat 2-3 times

**Expected Results**:
- Previous results are cleared
- No memory leaks
- Each scan completes successfully
- UI state resets properly between scans

**Status**: ☐ Pass ☐ Fail

---

### Test Case 13: UI Responsiveness
**Objective**: Ensure UI remains responsive during scan

**Steps**:
1. Start scanning a large drive
2. Try to resize the window
3. Try to expand/collapse tree nodes
4. Move window around screen

**Expected Results**:
- Window resizes smoothly
- UI doesn't freeze
- Progress updates continue
- No "Not Responding" in title bar

**Status**: ☐ Pass ☐ Fail

---

### Test Case 14: TreeView Interaction
**Objective**: Test tree expansion and navigation

**Steps**:
1. Complete a scan with nested folders
2. Expand various nodes
3. Collapse nodes
4. Select different items

**Expected Results**:
- Nodes expand/collapse smoothly
- Selection highlights correctly
- Size and percentage display properly for all items
- No duplicate entries

**Status**: ☐ Pass ☐ Fail

---

### Test Case 15: Status Bar Updates
**Objective**: Verify progress reporting

**Steps**:
1. Start a scan
2. Watch status bar messages
3. Watch progress bar

**Expected Results**:
- Status messages update regularly
- Current path is displayed (truncated if long)
- Item count increases
- Total size increases
- Progress bar shows activity

**Status**: ☐ Pass ☐ Fail

---

## Performance Benchmarks

### Expected Performance

| Scenario | Items | Time | Notes |
|----------|-------|------|-------|
| Small folder | 100 files | <1 second | Should be nearly instant |
| Medium folder | 10,000 files | 1-5 seconds | Depending on disk speed |
| Large folder | 100,000 files | 10-30 seconds | SSD vs HDD makes big difference |
| Entire drive | 1,000,000+ files | 2-10 minutes | Varies greatly by system |

### Memory Usage

- **Baseline**: ~50-100 MB (empty application)
- **Small scan** (1,000 items): ~60-120 MB
- **Medium scan** (10,000 items): ~100-200 MB
- **Large scan** (100,000+ items): ~200-500 MB

**Note**: Memory usage depends on path lengths and tree depth.

## Regression Testing

After any code changes, rerun these critical tests:
1. Test Case 2 (Large Drive Scan)
2. Test Case 3 (Cancellation)
3. Test Case 4 (Access Denied)
4. Test Case 13 (UI Responsiveness)

## Bug Tracking

| Bug ID | Description | Severity | Status |
|--------|-------------|----------|--------|
| - | - | - | - |

## Test Environment

Record your test environment when running tests:

- **OS Version**: Windows _______________
- **.NET Version**: _______________
- **CPU**: _______________
- **RAM**: _______________
- **Disk Type**: SSD / HDD / Network
- **Test Date**: _______________
- **Tester**: _______________

## Notes

Add any observations or issues found during testing:

```
_________________________________________________
_________________________________________________
_________________________________________________
```

