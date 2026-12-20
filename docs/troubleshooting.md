# 🛠️ Troubleshooting — everything we hit, with fixes

**Setup summary:** ClamAV unpacked → script + cs in the same folder → build exe with `csc.exe` → shortcut → Update signatures → scan. Defender stays ON throughout.

| Symptom | Cause | Fix |
|---|---|---|
| `clamscan.exe not found under: ...` | Wrong `-ClamRoot` | Point `-ClamRoot` at the folder containing the exes, or edit the script default |
| Scan refuses: "No signatures yet" | `database/` empty | Click **1. Update signatures** first — by design |
| Window seems frozen during scan | Old build buffered all output | Fixed in v1.0.0: output streams line by line, status shows current file |
| `Can't fstat descriptor 3` errors, exit 2 | Scanning through a junction (Models) | Excluded automatically for `C:/AI-Workspace`; for other junctions, scan the real target folder |
| `error CS1504: Source file 'e:\ClamAV-Simple.cs' could not be opened` | Commas in the ClamAV path split unquoted arguments | `-LiteralPath`, quoted destinations, `Set-Location -LiteralPath`, compile with relative names |
| Files "copied" but not there | Same comma trap in `Copy-Item` | Same fix; verify with `Test-Path -LiteralPath` |
| Blurry header icon | Extracted exe icon stretched | Fixed: official 250×250 logo embedded base64, Zoom mode |
| Resume restarts from the beginning | ClamAV has no mid-scan resume | Expected — Resume restarts the same target; scanning modifies nothing |
| Undo says some files permanently deleted | Those were Deleted, not Quarantined | Expected — prefer Quarantine when unsure |
| Drive missing from picker | Drive not ready (empty reader, locked) | Insert/unlock it and reopen Scan Drive; only ready drives list |


[← Back to README](../README.md)
