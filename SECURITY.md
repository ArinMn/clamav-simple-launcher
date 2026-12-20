# 🔐 Security Policy

## Supported versions

| Version | Supported |
|---|---|
| 1.0.x | ✅ |
| < 1.0 | ❌ |

## Reporting a vulnerability

Please report privately via GitHub **private vulnerability reporting** (Security tab → Report a vulnerability). Do not open a public issue for security problems.

## Scope

This project is a PowerShell/WinForms launcher around ClamAV's own `clamscan.exe`/`freshclam.exe`. In scope: anything that could make the launcher delete, move, or execute something the user did not choose (quarantine/delete/undo paths, argument handling, path handling). Out of scope: ClamAV engine detection quality (report to Cisco Talos), and Windows Defender behavior. The launcher never disables Defender and never scans or modifies anything without a click.
