# 📋 Example output — the real first run (2026-12-20)

## Update signatures

```text
=== Update signatures ===
ClamAV update process started at Sun Dec 20 02:10:02 2026
daily database available for update (local version: 28194, remote version: 28217)
Current database is 23 versions behind.
Downloading database patch # 28195...
... (patches 28196-28217) ...
Database test passed.
daily.cld updated (version: 28217, sigs: 355844, f-level: 90, builder: svc.clamav-publisher)
main.cvd database is up-to-date (version: 63, sigs: 3287027, f-level: 90, builder: tomjudge)
bytecode.cvd database is up-to-date (version: 339, sigs: 80, f-level: 90, builder: nrandolp)
--- exit code 0 ---
```

## Scan (clean, after the junction fix)

```text
----------- SCAN SUMMARY -----------
Known viruses: 3628218
Engine version: 1.5.5
Scanned directories: 763
Scanned files: 4848
Infected files: 0
Data scanned: 183.03 MiB
Data read: 120.28 MiB (ratio 1.52:1)
Time: 99.990 sec (1 m 39 s)
--- exit code 0 ---
```

## The run before the fix (why Models is excluded)

```text
Scanned directories: 788
Scanned files: 4921
Infected files: 0
Total errors: 6
LibClamAV Error: cl_scandesc_callback: Can't fstat descriptor 3   (x6)
--- exit code 2 ---
```

Those 6 errors were files reached through the `C:/AI-Workspace/Models` junction. Excluding that one directory turned exit 2 into exit 0.


[← Back to README](../README.md)
