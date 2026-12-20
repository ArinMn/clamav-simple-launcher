# 🏆 Measured results — reference machine, 2026-12-20

Windows 11, ClamAV 1.5.5 win.x64, signatures daily 28217 / main 63 / bytecode 339.

| Measurement | Value |
|---|---|
| Known viruses | 3,628,218 |
| Signature update | 23 daily patches (28194 → 28217), seconds |
| Workspace scan (clean run) | 763 dirs, 4,848 files, 183.03 MiB scanned |
| Infected | **0** |
| Errors | **0** (6 before junction exclusion) |
| Scan time | 99.990 s (1 m 39 s) |
| First scan (with junction) | 788 dirs, 4,921 files, 290.51 MiB, 103.276 s, exit 2 |

Notes: scan speed is ClamAV's, not the GUI's — the GUI adds live streaming only. Full-drive scans scale with drive size and file count; use Stop/Resume freely, nothing is modified by scanning.


[← Back to README](../README.md)
