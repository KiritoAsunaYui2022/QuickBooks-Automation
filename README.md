# QuickBooks Automation

Windows Forms utility for copying a name and amount, finding the matching QuickBooks row with OCR, and entering Per Diem.

**Run Paycheck and F8 trigger the full sequence through Save & Close.** Check each target and delay on the current display before starting. Test with a sample company first.

## Build

Open `QuickBooksAutomation.slnx` in Visual Studio with the .NET desktop workload, or use the .NET 11 SDK on Windows.

```powershell
dotnet build QuickBooksAutomation.slnx
dotnet run --project QuickBooksAutomation
```

## Publish for Windows x64

From the repository root, run

```powershell
dotnet publish QuickBooksAutomation/QuickBooksAutomation.csproj -c Release -r win-x64 --self-contained true -p:PublishProfile=Portable
```

Copy the entire `QuickBooksAutomation-win-x64` output folder to a writable location. Keep the executable, C++ runtime DLLs, `x64` and `tessdata` together. The app includes the .NET runtime.

## Configure and run

1. Place Get Name and Get Amount over the source fields. Place Find Name over the list of employees. The app continues only if exactly one row matches.
2. Leave the Paycheck step off to double-click the matched row. Turn it on to click the row once, then single-click or double-click the gold Paycheck target.
3. Position Paycheck Details, Unlock Net Pay, Per Diem, OK and Save & Close. Per Diem gets one click followed by Ctrl+V. The app does not read the pasted amount back before saving.
4. Adjust Step Delays in milliseconds and choose Save Settings. Recheck placement after moving windows or changing display scaling.

Debug builds use `settings.json` in the solution folder. Portable builds use a separate copy beside the executable. A first publish can seed the portable layout from local settings. The repository excludes these files.

## Dependencies

NuGet restores Tesseract and Tesseract.Drawing 5.2.0. The project includes the English OCR model and Microsoft Visual C++ x64 runtime files for the portable build. See [Notices](Notices/) for component information.
