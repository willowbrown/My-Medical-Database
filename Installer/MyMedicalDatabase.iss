; Windows installer for My Medical Database (Inno Setup 6).
;
; 1. Publish the app into a folder, e.g.
;      dotnet publish "My Medical Database\My Medical Database.csproj" -c Release -r win-x64 --self-contained true
;          -p:Platform=x64 -p:PublishSingleFile=true -o <publish folder>
; 2. Build the installer:
;      ISCC.exe /DSourceDir="<publish folder>" /DMyAppVersion=1.2.0 /O"<output folder>" Installer\MyMedicalDatabase.iss
;
; Result: My-Medical-Database-Setup.exe
;
; The program and its encryption library are installed under Program Files (or, if the user picks
; "only for me", under their own AppData). People's records are NOT kept there: they live in
; C:\Users\Public\Documents\mmd, so upgrading or uninstalling never touches them.

#ifndef MyAppVersion
  #define MyAppVersion "1.2.0"
#endif
#ifndef SourceDir
  #error Pass the publish folder: /DSourceDir="C:\path\to\publish"
#endif

#define MyAppName "My Medical Database"
#define MyAppPublisher "willowbrown"
#define MyAppURL "https://github.com/willowbrown/My-Medical-Database"
#define MyAppExeName "My Medical Database.exe"

[Setup]
; Keep this AppId the same in every version, so a new installer upgrades the old install.
AppId={{5B30B505-1A7F-40A5-90E5-C15149C5EBAD}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases/latest
VersionInfoVersion={#MyAppVersion}
DefaultDirName={autopf}\{#MyAppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
; 64-bit Windows 10/11 only (the program is a 64-bit build).
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
; Ask whether to install for everyone (needs admin) or only for the current user (no admin needed).
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
; Close a running copy before replacing its files.
CloseApplications=yes
SetupIconFile=..\My Medical Database\MedicalSnake.ico
OutputBaseFilename=My-Medical-Database-Setup
SolidCompression=yes
Compression=lzma2/max
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Only these three files, so nothing else that happens to be in the publish folder ends up in the setup.
Source: "{#SourceDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\e_sqlite3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceDir}\My Medical Database.dll.config"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; postinstall entries run as the person who started setup (not as the administrator account), which
; matters because the database key is tied to their Windows account.
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Messages]
FinishedLabel=Setup has finished installing [name] on your computer.%n%nYour records are kept separately in C:\Users\Public\Documents\mmd and are never removed by uninstalling. Remember to back up your key with Profile > Export Backup Key.
