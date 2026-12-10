#define AppName "iPhone 27 Simulator"
#define AppVersion "1.0.0"
#define AppExe "iPhone27Simulator.exe"

[Setup]
AppId={{B1A2E3D4-9C87-4A10-A123-27A0B1C2D3E4}
AppName={#AppName}
AppVersion={#AppVersion}
DefaultDirName={localappdata}\Programs\iPhone27Simulator
DefaultGroupName={#AppName}
OutputDir=Output
OutputBaseFilename=iPhone27Simulator-Setup
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#AppExe}

[Files]
Source: "Build\Windows\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autodesktop}\iPhone 27 Simulator"; Filename: "{app}\{#AppExe}"
Name: "{group}\iPhone 27 Simulator"; Filename: "{app}\{#AppExe}"

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch iPhone 27 Simulator"; Flags: postinstall nowait skipifsilent
