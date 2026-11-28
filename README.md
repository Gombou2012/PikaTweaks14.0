# PikaTweaks 14.0

A Windows 11 utility with a dark neon dashboard, opt-in registry preferences, user TEMP cleanup, DNS cache flush, and a restore center.

## Build
GitHub Actions builds a self-contained Windows x64 executable on every push to `main`.

1. Open the **Actions** tab.
2. Select **Build PikaTweaks 14.0**.
3. Run the workflow or wait for the push build to finish.
4. Download the `PikaTweaks-14.0-Windows-x64` artifact from the workflow run.

To publish a permanent GitHub Release, create and push a tag beginning with `v14.`, for example `v14.0.0`. The workflow attaches `PikaTweaks.exe` to that release.

## Safety
- Tweaks are opt-in and back up the original current-user registry value before applying.
- Cleanup only targets the current user's TEMP directory.
- No service disabling, driver replacement, Defender disabling, or automatic registry cleaning.
- Create a Windows restore point before changing settings.

This is an initial 14.0 build, not a 500+ tweak catalogue. Review settings before applying them.
