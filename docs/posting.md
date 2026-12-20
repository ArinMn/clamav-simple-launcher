# 📮 Posting — repo layout & checklist

## Layout

```text
ClamAV-Simple.ps1        the GUI (logo embedded)
ClamAV-Simple.cs         exe wrapper source
README.md  LICENSE  SECURITY.md
docs/                   install, architecture, example-output,
                        measured-results, troubleshooting,
                        fix-history, posting
.github/ISSUE_TEMPLATE/ bug + feature templates
.github/dependabot.yml  weekly github-actions updates
.devcontainer/          manual Codespaces only (prebuilds OFF)
social-preview.png      1280x640 banner
wiki-Home.md            wiki home source
```

## Suggested description & topics

- Description: "A sleek dark desktop launcher for ClamAV on Windows — update signatures, scan file/folder/drive live, quarantine/delete/undo. Defender stays ON."
- Topics: `clamav`, `antivirus`, `windows`, `powershell`, `winforms`, `scanner`

## Pre-push checklist

- [ ] Script ASCII-only, balanced braces, `-SelfTest` passes on the target machine
- [ ] No personal paths in the public default (`-ClamRoot` documented)
- [ ] README numbers match docs/measured-results.md
- [ ] Every docs page links back to README
- [ ] US spelling throughout
- [ ] Social preview 1280x640, exact text


[← Back to README](../README.md)
