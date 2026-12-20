# 🧾 Fix history — v0 → v2.0.0 (2026-12-20)

Built live, tested live, fixed live:

1. **v0.1 — three buttons.** Update / Scan file-folder / Scan AI-Workspace. Signatures updated (daily 28194 → 28217), first scan clean (0 infected) but 6 `fstat` errors from the Models junction, and no live progress — the window just sat there.
2. **Live streaming + junction exclusion.** Output now streams line by line with the current file in the status line; `Models` excluded for the workspace scan. Re-scan: 0 infected, 0 errors, exit 0.
3. **Separate Scan File / Scan Folder.** Killed the confusing Yes/No/Cancel "Scan what?" dialog.
4. **Modern sleek redesign.** Dark header, official ClamAV logo, neutral buttons — colors only on hover (1–4 red, Stop always red, Quarantine orange, Delete pink, Undo slate).
5. **Exe launcher + desktop shortcut.** `ClamAV-Simple.cs` compiled with built-in `csc.exe`; shortcut icon from `clamscan.exe`. Comma-in-path trap found and documented.
6. **Stop / Quarantine / Delete / Undo.** Infected files parsed from `FOUND` lines; quarantine is a manifest-backed move, undo restores originals.
7. **Scan Drive replaces Scan AI-Workspace.** All ready drives detected (flash included), spaced columns: Drive, Label, Free, Total, Type — then File System, Last Scanned, Infected Found, Status, with right-click header toggles and saved history.
8. **Sharp logo.** Official 250×250 ClamAV logo embedded base64; no more blurry stretched icon.
9. **Resume Scan.** Beside Stop, green hover; restarts the last target (ClamAV has no true mid-scan resume).
10. **v1.0.0.** Public default `-ClamRoot` generalized to `C:/Program Files/ClamAV`; docs, templates, and this repo.
11. **v2.0.0 — the tools row.** Schedule Scan (daily 02:00), Explorer right-click menu for files + folders, History, Quarantine Mgr, Exclusions, Auto-Update (daily 01:30, headless `-UpdateOnly`). Exe wrapper now forwards `-ScanPath` so Explorer launches straight into a scan.
12. **Tools row anchored bottom + minimum window size.** The new row hid under the status/output box on resize; anchoring it to the bottom keeps it permanently visible.
13. **Real icon everywhere.** Multi-size `ClamAV-Simple.ico` built from the official logo, embedded in the exe with `/win32icon:`; the Explorer menu registry `Icon` value points at the `.ico` file (pointing at the exe showed a broken file icon, and comma paths break unquoted icon strings). Verified live: right-click file and folder both show the red ClamAV face and scan.


[← Back to README](../README.md)

## v2.1.0 — 2026-12-20

- Schedule/auto-update day+time pickers (AM/PM), Clear buttons
- Status pop-out (fixed size), Explorer Add/Remove/Cancel dialog
- Exclusions manager list with X remove
- Taskbar ClamAV icon; wrapper stays alive (Task Manager shows ClamAV-Simple)
- Removed heavy Get-ScheduledTask / registry wildcard queries that froze the UI
