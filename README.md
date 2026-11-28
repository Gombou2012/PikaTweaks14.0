# PikaTweaks 14.0

PikaTweaks is a Windows 11 tuning utility with a dark neon interface, searchable tweak library, gaming profiles, user TEMP cleanup, DNS cache flush, system overview and a registry restore center.

## Download the Windows app

**[Open the latest GitHub Actions build](https://github.com/Gombou2012/PikaTweaks14.0/actions/workflows/build.yml)**

1. Open the latest successful **Build PikaTweaks 14.0** run.
2. Scroll to **Artifacts** at the bottom of the run page.
3. Download **PikaTweaks-14.0-Windows-x64**.
4. Extract the ZIP and run `PikaTweaks.exe`, or use the included setup installer if present.

Every push to `main` builds a self-contained Windows x64 EXE, a per-user Windows setup installer, and SHA-256 checksums. To publish a permanent GitHub Release, create a tag beginning with `v14.` (for example `v14.0.1`); the workflow attaches the EXE, installer and checksums to that release.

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
