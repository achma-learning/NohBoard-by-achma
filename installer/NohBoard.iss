#ifndef AppVersion
  #define AppVersion "1.5.0"
#endif

[Setup]
AppId={{8E9B7D4A-3B42-4F55-9A1C-4A2F0E8B6C91}
AppName=NohBoard by achma
AppVersion={#AppVersion}
AppPublisher=achma-learning
AppPublisherURL=https://github.com/achma-learning/NohBoard-by-achma
AppSupportURL=https://github.com/achma-learning/NohBoard-by-achma/releases
AppUpdatesURL=https://github.com/achma-learning/NohBoard-by-achma/releases
DefaultDirName={autopf}\NohBoard
DefaultGroupName=NohBoard
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir=..\dist
OutputBaseFilename=NohBoard-by-achma-v{#AppVersion}-Setup
SetupIconFile=..\NohBoard\NohBoard\NohBoard2.ico
UninstallDisplayIcon={app}\NohBoard.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "startup"; Description: "Start NohBoard automatically when Windows starts"; GroupDescription: "Startup:"; Flags: unchecked

[Files]
Source: "..\publish-sc\NohBoard.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\keyboards\*"; DestDir: "{app}\keyboards"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\NohBoard"; Filename: "{app}\NohBoard.exe"; WorkingDir: "{app}"
Name: "{group}\Uninstall NohBoard"; Filename: "{uninstallexe}"
Name: "{autodesktop}\NohBoard"; Filename: "{app}\NohBoard.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "NohBoard"; ValueData: """{app}\NohBoard.exe"""; Flags: uninsdeletevalue; Tasks: startup

[Run]
Filename: "{app}\NohBoard.exe"; Description: "{cm:LaunchProgram,NohBoard}"; Flags: nowait postinstall skipifsilent
