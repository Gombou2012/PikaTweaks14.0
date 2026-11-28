#define AppName "PikaTweaks"
#define AppVersion "14.0.0"
#define AppPublisher "PikaTweaks"
#define AppExeName "PikaTweaks.exe"

[Setup]
AppId={{A4F5B260-2E74-4F08-A62C-14D0B7C14014}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\PikaTweaks
DefaultGroupName=PikaTweaks
OutputDir=installer-output
OutputBaseFilename=PikaTweaks-14.0-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\{#AppExeName}
DisableProgramGroupPage=yes

[Files]
Source: "publish\PikaTweaks.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\PikaTweaks"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\PikaTweaks"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch PikaTweaks"; Flags: postinstall nowait skipifsilent
