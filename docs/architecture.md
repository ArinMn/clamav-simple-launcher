# ⚙️ Architecture — one script, one wrapper, zero magic

## Pieces

| Piece | Job |
|---|---|
| `ClamAV-Simple.ps1` | The whole GUI: WinForms window, buttons, streaming, quarantine/undo, drive picker |
| `ClamAV-Simple.cs` | Tiny exe wrapper: starts the script hidden, forwards args (`-ScanPath`) |
| `ClamAV-Simple.ico` | Multi-size icon from the official logo; embedded via `/win32icon:`, also the Explorer-menu icon |
| `%LOCALAPPDATA%\clamav-exclusions.txt` | Exclusion fragments → `--exclude-dir=` on every scan |
| Task Scheduler | Optional: signature update daily 01:30 (`-UpdateOnly`), folder scan daily 02:00 (`-ScanPath`) |
| `HKCU\Software\Classes\*\shell` + `Directory\shell` | Optional Explorer right-click “Scan with ClamAV Simple” |
| `clamscan.exe` / `freshclam.exe` | The actual ClamAV engine — untouched, unmodified |
| `%LOCALAPPDATA%\clamav-history.json` | Per-target last-scanned / infected / status |
| `%LOCALAPPDATA%\ClamAV-Quarantine` | Quarantined files, timestamp-prefixed |
| `%TEMP%\clamav-undo.json` | Undo manifest for the last clean action |

## How a scan flows

1. `Get-ClamLayout` locates the exes under `-ClamRoot` (direct, else recursive search).
2. `Ensure-ClamConfig` creates `database/` and a real `freshclam.conf` (mirror, DNS info, certs dir) only if missing or still the stock `Example` file.
3. Scan refuses to start with no `.cvd`/`.cld` signatures — Update first, always.
4. `clamscan -r --verbose` runs with redirected stdout, read **line by line**; each line updates the status label and output box live, and lines ending in `FOUND` are collected into the infected list.
5. On exit: summary, exit-code verdict (0 clean / 1 infected / other error), history saved.

## Design rules that keep it safe

- **Report first.** Scanning never deletes, moves, or quarantines anything by itself.
- **Quarantine before delete.** Quarantine is a move + manifest, fully undoable. Delete asks for confirmation and is permanent.
- **Stop is instant.** Stop kills the child process; Resume restarts the same target (ClamAV has no mid-scan resume — restarting is the honest version).
- **Junctions excluded where known.** Scanning `C:/AI-Workspace` adds `--exclude-dir=Models` because that junction produced `Can't fstat descriptor 3` errors.
- **Defender stays ON.** On-demand second opinion only; no real-time hooks, no services, no scheduled tasks.

## Drive picker

`[System.IO.DriveInfo]::GetDrives()` filtered to ready drives (flash drives included), shown as a details ListView: Drive, Label, Free, Total, Type, File System, Last Scanned, Infected Found, Status. Right-clicking the header opens a checkbox menu that toggles each column's width between 0 and its remembered width.


[← Back to README](../README.md)
