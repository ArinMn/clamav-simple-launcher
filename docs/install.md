# 🚀 Install — five minutes, no installers

> **Not tied to one folder layout:** the launcher finds `clamscan.exe` and `freshclam.exe` under whatever `-ClamRoot` you give it, recursively. Program Files, a tools folder, a USB stick — all fine.

## Steps

1. Unpack ClamAV for Windows (built/tested against **1.5.5 win.x64**) somewhere permanent, e.g. `C:/Program Files/ClamAV`.
2. Copy `ClamAV-Simple.ps1`, `ClamAV-Simple.cs`, and `ClamAV-Simple.ico` into that folder.
3. If the folder is not `C:/Program Files/ClamAV`, edit the `$ClamRoot` default at the top of `ClamAV-Simple.ps1`, or always launch with `-ClamRoot`.
4. Build the exe launcher (compiler ships with Windows):

```powershell
cd "C:/Program Files/ClamAV"
& C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /target:winexe /win32icon:ClamAV-Simple.ico /out:ClamAV-Simple-Launcher.exe ClamAV-Simple.cs
```

5. Desktop shortcut → target `ClamAV-Simple-Launcher.exe`, working directory = the ClamAV folder. The ClamAV icon is baked into the exe via `/win32icon:`.
6. First run: click **1. Update signatures**. The script creates `database/` and a working `freshclam.conf` if they're missing, and refuses to scan before signatures exist.
7. Optional v2 tools (bottom row): **Explorer Menu** adds right-click “Scan with ClamAV Simple” to files and folders (registry under `HKCU\Software\Classes`, icon = `ClamAV-Simple.ico`); **Auto-Update** schedules a daily 01:30 headless signature update; **Schedule Scan** schedules a daily 02:00 folder scan; **Exclusions** edits `%LOCALAPPDATA%\clamav-exclusions.txt`.

## Run without the exe

```powershell
powershell -ExecutionPolicy Bypass -File "C:/Program Files/ClamAV/ClamAV-Simple.ps1"
powershell -ExecutionPolicy Bypass -File "D:/Tools/ClamAV/ClamAV-Simple.ps1" -ClamRoot "D:/Tools/ClamAV"
```

## Self-test (no GUI)

```powershell
powershell -ExecutionPolicy Bypass -File ClamAV-Simple.ps1 -SelfTest
# CLAMSCAN=... FRESHCLAM=... DATABASE=... CLAMAV GUI SELFTEST OK
```

## ⚠️ The comma-path trap

If your ClamAV path contains commas, unquoted PowerShell destinations split at the comma — files silently land in the wrong folder and `csc.exe` reports `Source file 'e:\ClamAV-Simple.cs' could not be opened`. Fix: `-LiteralPath` on copy commands, quoted destinations, and `Set-Location -LiteralPath` before compiling with relative filenames.

## Restart rules

None. It's a script + a tiny launcher; close the window and it's gone. Scan history lives in `%LOCALAPPDATA%\clamav-history.json`, quarantine in `%LOCALAPPDATA%\ClamAV-Quarantine`, exclusions in `%LOCALAPPDATA%\clamav-exclusions.txt`. Scheduled tasks (only if you clicked them): “ClamAV Simple Signature Update” 01:30, “ClamAV Simple Daily Scan” 02:00 — remove anytime in Task Scheduler.


[← Back to README](../README.md)
