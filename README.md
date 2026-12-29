# QuickBooks Automation

Windows Forms utility for copying a name and amount, finding the matching QuickBooks row with OCR, and entering Per Diem.

**Run Paycheck and F8 trigger the full sequence including both Save Anyways confirmations, Save & Close, Yes and the final Excel clicks.** Check each target and delay on the current display before starting. Test with a sample company first.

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
2. With Paycheck step off, the pointer moves to the match, waits 100 ms and double-clicks. Check **Single-click first, then double-click** to add one click and a further 650 ms wait before double-clicking. Both waits are editable. The separate Paycheck step always selects the row once, then clicks the gold Paycheck target in the selected mode.
3. Position the QuickBooks boxes in this order. **Paycheck Details → Unlock Net Pay → OK (Unlock) → Per Diem → OK → Save Anyways (1) → Save Anyways (2) → Save & Close → Yes**. Per Diem gets one click followed by Ctrl+V. The two OK boxes are independent. Both Save Anyways clicks use the same box with separate waits. The app does not read back the pasted amount or check which prompts appeared. Confirm that your workflow shows both prompts before running.
4. Position Fill Color over the part of the Excel paint bucket that applies the chosen color. Position Down Arrow over the control you want clicked last. After Yes, the app clicks Get Name → Fill Color → Get Amount → Fill Color → Down Arrow. These five clicks do not use the clipboard.
5. Scroll through Step Delays to adjust each wait in milliseconds and choose Save Settings. Recheck placement after moving windows or changing display scaling.

## Stop and repeat

**Esc** and **Stop** cancel the current run and pending repeats, including during the delay after Down Arrow. Esc is reserved only during automation, even when another window has focus. If Windows cannot register Esc, the title bar says so and the Stop button remains available. A click or paste already sent cannot be undone. Review any partial changes before starting again. F8 and Run Paycheck always start at Get Name.

- **Repeat** in Step Delays is off by default. When enabled, a successful Down Arrow click starts the **Down Arrow → Repeat Get Name** wait (1,000 ms by default). The next run copies both cells again. Errors end the loop. If the same name and numeric amount occur on two consecutive rows, automation stops before the second QuickBooks search. Verify the row before manually restarting. The comparison covers only the current run and its repeats.
- **Get Name after Yes** is off by default. Turn it on to send a single click, wait 100 ms, then double-click the same cell before Fill Color. Change the wait in **Get Name click → Double-click Get Name**. The initial cell copies are unchanged.
- Choose **Save Settings** to keep these options in `settings.json`. Repeat uses Enabled and DelayMs. ReturnToGetName uses DoubleClickAfterSingle and ClickToDoubleClickMs. When upgrading from v3, copy the previous settings file beside the new executable before launch. Check the targets and try a sample company before enabling Repeat.

## Upgrading from v2

Copy your previous `settings.json` beside the new executable before launch. Position OK (Unlock), Save Anyways and Yes and choose Save Settings. Review the last five Excel delays, which initially inherit the old AfterSaveAndCloseMs and BetweenClicksMs values. Once saved, ExcelStepDelaysMs stores the five waits in sequence, starting with Yes → Get Name. The old values are only used to import older settings.

FindName stores ClickFirst, MoveToClickMs and ClickToDoubleClickMs. Paycheck stores the original five targets in Steps, plus UnlockOk, SaveAnyways, SaveAnywaysAgainMs and Yes. Each target's DelayMs applies before its click.

## Settings file

**Open Settings** opens the active `settings.json` in Notepad. Save your edits before running. The following two sections are read at the start of each run. Use Load Settings for manual changes to box positions and the delays displayed on the form.

| ExcelTiming | Default | Purpose |
| --- | --- | --- |
| MoveToClickMs | 150 | Pause after moving to an Excel target, before clicking |
| ClickToCopyMs | 300 | Pause before Ctrl+C for Get Name and Get Amount |

Set a delay to zero to skip that wait. These waits are in addition to the Step Delays on the form.

| PaycheckChecks | Default | When true |
| --- | --- | --- |
| RequireSameProcess | false | Require the target to belong to the process under the matched name |
| RequireActiveWindow | false | Require the target window to be in the foreground |
| CheckFormOverlap | true | Stop if the form covers the target center |
| CheckClickAccepted | true | Stop if Windows does not accept all mouse events |

These switches apply from the optional Paycheck click through Yes. With the first two off, another window at a target can receive clicks or the paste. Windows accepting a click does not confirm that QuickBooks saved the change. If Excel steps are interrupted after Save & Close, check the paycheck before running again.

Debug builds use `settings.json` in the solution folder. Portable builds use a separate copy beside the executable. A first publish can seed the portable layout from local settings. The repository excludes these files.

## Dependencies

NuGet restores Tesseract and Tesseract.Drawing 5.2.0. The project includes the English OCR model and Microsoft Visual C++ x64 runtime files for the portable build. See [Notices](Notices/) for component information.
