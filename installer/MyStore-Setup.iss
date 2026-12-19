[Setup]
AppName=My Store
AppVersion=1.1.0
AppPublisher=My Store
DefaultDirName={autopf}\My Store
DefaultGroupName=My Store
DisableProgramGroupPage=yes
OutputDir=..\publish
OutputBaseFilename=MyStore-Setup-x64
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Files]
Source: "..\publish\App\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\My Store"; Filename: "{app}\MyStore.exe"
Name: "{autodesktop}\My Store"; Filename: "{app}\MyStore.exe"
