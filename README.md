# PikaTweaks 14.0

PikaTweaks is a Windows 11 tuning utility with a dark neon interface, searchable tweak library, gaming profiles, user TEMP cleanup, DNS cache flush, system overview and a registry restore center.

## Build and download

GitHub Actions builds a self-contained Windows x64 EXE, a per-user Windows setup installer, and SHA-256 checksums on every push to `main`.

1. Open the **Actions** tab.
2. Select **Build PikaTweaks 14.0**.
3. Wait for the build to complete successfully.
4. Download the `PikaTweaks-14.0-Windows-x64` artifact.

To publish a permanent GitHub Release, create a tag beginning with `v14.` (for example `v14.0.1`). The workflow attaches the EXE, installer and checksums to that release.

## Current feature set

- Dark PikaTweaks dashboard and Windows system overview.
- Searchable, category-filtered curated Windows tweak library.
- Competitive and Balanced profiles with confirmation before applying.
- Registry backups before each setting change.
- Restore Center for rolling back saved settings.
- User TEMP cleanup (locked files are skipped).
- DNS resolver cache flush.
- Per-user Windows installer and desktop/start-menu shortcuts.

## Safety and limitations

- Registry preferences are opt-in and target the current Windows user.
- Create a Windows restore point and review each change before applying it.
- Cleanup only targets the current user's TEMP folder.
- The app does not disable Microsoft Defender, Firewall, Windows Update or essential services.
- Performance improvements vary by device and game; no FPS gain is guaranteed.
- The current catalogue is a small curated starter library, not 500+ verified tweaks.
- This build has no implemented Pro licensing, payment, auto-update service, telemetry dashboard or digital code-signing certificate.
- Test on clean Windows 11 installations before distributing it commercially. The first public build should be considered beta until broader compatibility testing is complete.

## Build locally

Install the .NET 8 SDK and Inno Setup 6, then publish the app:

```powershell
dotnet publish PikaTweaks/PikaTweaks.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

Compile `installer/PikaTweaks.iss` with Inno Setup Compiler after publishing.
