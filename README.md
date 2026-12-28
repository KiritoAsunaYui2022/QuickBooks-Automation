# QuickBooks Automation

Windows Forms utility for copying a name and amount, finding the matching QuickBooks row with OCR, and entering Per Diem.

**Run Paycheck and F8 trigger the full sequence through Save & Close and the final Excel clicks.** Check each target and delay on the current display before starting. Test with a sample company first.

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

1. Place Get Name and Get Amount over individual Excel cells. Each gets a single click followed by Ctrl+C. Place Find Name over the list of employees. The app continues only if exactly one row matches.
2. Leave the Paycheck step off to double-click the matched row. Turn it on to click the row once, then single-click or double-click the gold Paycheck target.
3. Position Paycheck Details, Unlock Net Pay, Per Diem, OK and Save & Close. Per Diem gets one click followed by Ctrl+V. The app does not read the pasted amount back before saving.
4. Position Fill Color over the part of the Excel paint bucket that applies the chosen color. Position Down Arrow over the control you want clicked last. After Save & Close, the app clicks Get Name → Fill Color → Get Amount → Fill Color → Down Arrow. These five clicks do not use the clipboard.
5. Adjust Step Delays in milliseconds and choose Save Settings. Recheck placement after moving windows or changing display scaling.

## Settings file

**Open Settings** opens the active `settings.json` in Notepad. Save your edits before running. The following two sections are read at the start of each run. Use Load Settings for manual changes to box positions and the delays displayed on the form.

| ExcelTiming | Default | Purpose |
| --- | --- | --- |
| MoveToClickMs | 150 | Pause after moving to an Excel target, before clicking |
| ClickToCopyMs | 300 | Pause before Ctrl+C for Get Name and Get Amount |
| AfterSaveAndCloseMs | 1000 | Wait after Save & Close before returning to Excel |
| BetweenClicksMs | 250 | Wait before moving to each subsequent Excel target |

Set a delay to zero to skip that wait. These waits are in addition to the Step Delays on the form.

| PaycheckChecks | Default | When true |
| --- | --- | --- |
| RequireSameProcess | false | Require the target to belong to the process under the matched name |
| RequireActiveWindow | false | Require the target window to be in the foreground |
| CheckFormOverlap | true | Stop if the form covers the target center |
| CheckClickAccepted | true | Stop if Windows does not accept all mouse events |

These switches apply from the optional Paycheck click through Save & Close. With the first two off, another window at a target can receive clicks or the paste. Windows accepting a click does not confirm that QuickBooks saved the change. If Excel steps are interrupted after Save & Close, check the paycheck before running again.

Debug builds use `settings.json` in the solution folder. Portable builds use a separate copy beside the executable. A first publish can seed the portable layout from local settings. The repository excludes these files.

## Dependencies

NuGet restores Tesseract and Tesseract.Drawing 5.2.0. The project includes the English OCR model and Microsoft Visual C++ x64 runtime files for the portable build. See [Notices](Notices/) for component information.
