# 🦪 ClamAV Simple Launcher — the friendly face for a command-line clam

**ClamAV is a great scanner with zero buttons. This gives it buttons.** Update signatures, scan a file, a folder, or a whole drive, watch every file scroll by live, and quarantine or delete what it finds — all from one sleek dark window, while Windows Defender stays ON and keeps doing its day job.

![Windows](https://img.shields.io/badge/Windows-11-0078D6?style=for-the-badge&logo=windows)
![PowerShell](https://img.shields.io/badge/PowerShell-5.1%2B-5391FE?style=for-the-badge&logo=powershell)
![ClamAV](https://img.shields.io/badge/ClamAV-1.5.5-B91C1C?style=for-the-badge)
![WinForms](https://img.shields.io/badge/UI-WinForms-7C3AED?style=for-the-badge)
![No installs](https://img.shields.io/badge/extra%20installs-none-16A34A?style=for-the-badge)
![Version](https://img.shields.io/badge/version-2.0.0-F59E0B?style=for-the-badge)
[![License](https://img.shields.io/badge/license-Apache%202.0-0EA5E9?style=for-the-badge)](LICENSE)

---

## 🖥️ Works with

Any Windows box that already has ClamAV unpacked somewhere — the launcher just needs to know the folder. It was built and tested live on one machine, and everything else below should work for the same boring, reliable reasons (same PowerShell, same WinForms, same `clamscan.exe`).

| Setup | Status |
|---|---|
| Windows 11 + ClamAV 1.5.5 (win.x64) + PowerShell | ✅ Tested live — signatures updated, full workspace scan clean |
| Windows 10 + ClamAV 1.5.x | Should work — same WinForms + PowerShell 5.1 runtime |
| ClamAV in a custom folder (not Program Files) | Should work — pass `-ClamRoot "your/folder"` or edit the default |
| Windows Defender running alongside | ✅ Tested live — this is on-demand only, Defender stays ON |

Most certain untested setup: Windows 10, because nothing here uses a Windows-11-only API.

---

## 🎛️ What it does

One window, three rows of buttons, zero mystery:

| Button | What happens |
|---|---|
| 🔄 **1. Update signatures** | Runs `freshclam`, streams the download live, creates `freshclam.conf` + `database/` if missing |
| 📄 **2. Scan File** | File picker → scans just that file |
| 📁 **3. Scan Folder** | Folder picker → recursive scan |
| 💽 **4. Scan Drive** | Detects every ready drive (flash drives included) → column picker → full drive scan |
| 🛑 **Stop** | Kills the running scan/update immediately |
| ▶️ **Resume Scan** | Restarts the last scan target (ClamAV has no mid-file resume — see below) |
| 🧺 **Quarantine Infected** | Moves infected files to `%LOCALAPPDATA%\ClamAV-Quarantine` |
| 🗑️ **Delete Infected** | Deletes infected files for good (with a confirm first) |
| ↩️ **Undo Last Clean** | Puts quarantined files back exactly where they were |
| ⏰ **Schedule Scan** | Pick a folder → daily 02:00 scan via Task Scheduler |
| 🖱️ **Explorer Menu** | Installs right-click **“Scan with ClamAV Simple”** on files + folders, with the real ClamAV icon |
| 📜 **History** | Shows saved scan history (target, time, infected count, status) |
| 🧺 **Quarantine Mgr** | Lists what's in quarantine, sizes and dates |
| 🚫 **Exclusions** | Opens `%LOCALAPPDATA%\clamav-exclusions.txt` — one folder/fragment per line, applied to every scan |
| 🔄 **Auto-Update** | Daily 01:30 signature update via Task Scheduler (headless `-UpdateOnly`) |

> **One thing to know:** this is an *on-demand* scanner, not a replacement antivirus. There is no real-time protection here and there never will be — keep Windows Defender (or your AV) ON. ClamAV Simple is the second opinion you run when you want one.

The little details that make it feel alive:

- 📜 **Live status** — the status line and output box show the exact file being scanned, as it happens. No more staring at a frozen window wondering if it's working.
- 🖱️ **Hover colors** — options 1–4 turn ClamAV red under your mouse, Stop stays red, Quarantine glows orange, Delete pink, Undo slate, Resume green.
- 🌑 **Sleek dark header** — near-black panels, white title, and the official ClamAV mascot (250×250 logo, embedded base64 right in the script — no extra image file to lose).
- 💽 **Drive picker with real columns** — Drive | Label | Free | Total | Type | File System | Last Scanned | Infected Found | Status. **Right-click the column header** to show/hide any column. Scan history is remembered per drive.
- 🔗 **Junction-aware** — scanning `C:/AI-Workspace` automatically excludes the `Models` junction, which otherwise produces `Can't fstat descriptor` errors.
- 🚀 **A real `.exe`** — a tiny C# wrapper (`ClamAV-Simple.cs`) compiled with the built-in Windows `csc.exe` and `/win32icon:ClamAV-Simple.ico`, so the shortcut **and** the Explorer right-click menu show the sharp red ClamAV face. The exe forwards arguments, so `-ScanPath "file"` (what Explorer sends) opens the GUI already scanning.
- 📌 **Tools row anchored to the bottom** — Schedule / Explorer Menu / History / Quarantine Mgr / Exclusions / Auto-Update stay put when you resize; the window also has a minimum size so nothing hides under the status box.

*Motto: report first, delete never-by-accident.*

---

## ⚙️ How it works

```mermaid
flowchart LR
    A[🖱️ You click a button] --> B[🦪 ClamAV Simple GUI<br/>PowerShell + WinForms]
    B --> C{Which button?}
    C -->|Update| D[freshclam.exe]
    C -->|Scan| E[clamscan.exe --verbose]
    D --> F[📜 Live output stream]
    E --> F
    F --> G[✅ Clean / 🦠 Infected list]
    G --> H[🧺 Quarantine] --> I[↩️ Undo]
    G --> J[🗑️ Delete]
```

Pure PowerShell + WinForms. No extra installs, no modules, no network calls of its own — `freshclam` talking to `database.clamav.net` is the only traffic, and only when you click Update.

---

## 🧭 The algorithm

```mermaid
flowchart TD
    A[Start] --> B[Find clamscan.exe + freshclam.exe<br/>under ClamRoot]
    B --> C{Signatures present?}
    C -->|No| D[Refuse scan:<br/>click Update first]
    C -->|Yes| E[Run clamscan -r --verbose]
    E --> F[Stream every line live<br/>to status + output]
    F --> G{Line ends with FOUND?}
    G -->|Yes| H[Add to infected list]
    G -->|No| F
    H --> I[Scan ends: summary +<br/>save drive history]
    I --> J{You decide}
    J --> K[Quarantine → Undo available]
    J --> L[Delete → permanent]
    J --> M[Do nothing → report only]
```

Order of priorities: **never delete silently → always show progress → always offer undo for quarantine.**

---

## 🏆 Results at a glance

The first real run, on the machine it was built for (Windows 11, ClamAV 1.5.5):

| | |
|---|---|
| Signatures | daily 28194 → **28217** (23 patches), main 63, bytecode 339 |
| Known viruses | **3,628,218** |
| Scanned | 763 directories, 4,848 files, 183.03 MiB |
| **Infected files** | **0** ✅ |
| Errors | **0** (after the junction exclusion) |
| Time | 1 m 39 s |

Full numbers in [docs/measured-results.md](docs/measured-results.md).

---

## 🚀 Quick start

1. Download/unpack ClamAV for Windows (this was built against **1.5.5 win.x64**) and note the folder, e.g. `C:/Program Files/ClamAV`.
2. Drop `ClamAV-Simple.ps1`, `ClamAV-Simple.cs`, and `ClamAV-Simple.ico` into that same ClamAV folder.
3. If your ClamAV folder is **not** `C:/Program Files/ClamAV`, either edit the `$ClamRoot` default at the top of the script or launch with the parameter (step 5).
4. Build the little exe launcher with the compiler already on every Windows box:

```powershell
cd "C:/Program Files/ClamAV"
& C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe /target:winexe /win32icon:ClamAV-Simple.ico /out:ClamAV-Simple-Launcher.exe ClamAV-Simple.cs
```

5. Or skip the exe and run the script directly:

```powershell
powershell -ExecutionPolicy Bypass -File "C:/Program Files/ClamAV/ClamAV-Simple.ps1"
# custom ClamAV location:
powershell -ExecutionPolicy Bypass -File "D:/Tools/ClamAV/ClamAV-Simple.ps1" -ClamRoot "D:/Tools/ClamAV"
```

6. Make a desktop shortcut to `ClamAV-Simple-Launcher.exe` (icon is baked in). First click inside: **1. Update signatures**. Then click **Explorer Menu** once to get right-click scanning everywhere, and **Auto-Update** if you want signatures fresh every morning.

> ⚠️ **Path gotcha learned the hard way:** if your ClamAV folder path contains commas, PowerShell copy commands need `-LiteralPath` and quoted destinations, or the path gets split at the comma and files land in the wrong place. Forward slashes in paths work fine everywhere here.

Full walkthrough: [docs/install.md](docs/install.md).

---

## 🗣️ How to use it

- **First time ever:** Update signatures → Scan Folder on something small → watch the live status → enjoy the `Infected files: 0`.
- **Suspicious download:** Scan File on it before opening. If it's flagged, Quarantine first, think later — Undo can always put it back.
- **Whole drive:** Scan Drive → pick from the columns (check *Last Scanned* so you don't redo yesterday's drive) → Scan Selected Drive. Big drives take a while; Stop works instantly, Resume restarts that drive's scan.
- **Right-click the drive-picker header** to toggle columns — hide File System, keep Last Scanned + Infected Found, whatever you like.
- **Paths:** forward slashes (`C:/AI-Workspace`) are welcome everywhere; the script handles the rest.

---

## 📋 Example output

Trimmed from the real first clean run:

```text
=== Update signatures ===
daily.cld updated (version: 28217, sigs: 355844, f-level: 90)
main.cvd database is up-to-date (version: 63, sigs: 3287027)
bytecode.cvd database is up-to-date (version: 339, sigs: 80)
--- exit code 0 ---

----------- SCAN SUMMARY -----------
Known viruses: 3628218
Engine version: 1.5.5
Scanned directories: 763
Scanned files: 4848
Infected files: 0
Data scanned: 183.03 MiB
Time: 99.990 sec (1 m 39 s)
--- exit code 0 ---
```

**If Infected files is not 0, quarantine first and delete only when you're sure — quarantine has Undo, delete does not.**

Full run: [docs/example-output.md](docs/example-output.md).

---

## 📚 Docs

| Page | What's in it |
|---|---|
| [docs/install.md](docs/install.md) | Full setup: ClamAV folder, exe build, shortcut, comma-path trap |
| [docs/architecture.md](docs/architecture.md) | How the GUI, streaming, quarantine/undo, and drive history work |
| [docs/example-output.md](docs/example-output.md) | The full real first run, update + scan |
| [docs/measured-results.md](docs/measured-results.md) | Live numbers from the reference machine |
| [docs/troubleshooting.md](docs/troubleshooting.md) | Every failure we hit, with the exact fix |
| [docs/fix-history.md](docs/fix-history.md) | How v1.0.0 → v2.0.0 was built, fix by fix |
| [docs/posting.md](docs/posting.md) | Repo layout and pre-push checklist |

---

## 🦪 Footer

ClamAV Simple Launcher **v2.0.0** · built 2026-12-20 · for Windows 11 + ClamAV 1.5.5 · Apache 2.0

*Report first, delete never-by-accident. Defender stays ON.* 🛡️
