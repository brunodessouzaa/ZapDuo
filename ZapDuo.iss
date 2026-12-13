[Setup]
AppId=MultiZap.Desktop
AppName=ZapDuo
AppVersion=2.5.0
AppPublisher=Bruno de Souza
AppPublisherURL=https://zapduo.com.br/
AppSupportURL=https://zapduo.com.br/
LicenseFile=LICENSE
VersionInfoCompany=Bruno de Souza
VersionInfoCopyright=© 2026 Bruno de Souza
VersionInfoVersion=2.5.0.0
SetupIconFile=Assets\zapduo.ico
UninstallDisplayIcon={app}\ZapDuo.exe
DefaultDirName={localappdata}\Programs\ZapDuo
UsePreviousAppDir=yes
DefaultGroupName=ZapDuo
PrivilegesRequired=lowest
MinVersion=10.0
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
OutputDir=installer
OutputBaseFilename=ZapDuo-2.5.0-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ShowLanguageDialog=yes
[Languages]
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
[CustomMessages]
ptbr.AppLanguage=pt-BR
en.AppLanguage=en-US
es.AppLanguage=es-ES
de.AppLanguage=de-DE
it.AppLanguage=it-IT
ptbr.LaunchZapDuo=Abrir ZapDuo
en.LaunchZapDuo=Launch ZapDuo
es.LaunchZapDuo=Abrir ZapDuo
de.LaunchZapDuo=ZapDuo öffnen
it.LaunchZapDuo=Apri ZapDuo
ptbr.CheckRequirements=Verificando e instalando requisitos Microsoft...
en.CheckRequirements=Checking and installing Microsoft prerequisites...
es.CheckRequirements=Comprobando e instalando requisitos de Microsoft...
de.CheckRequirements=Microsoft-Voraussetzungen werden geprüft und installiert...
it.CheckRequirements=Verifica e installazione dei prerequisiti Microsoft...
ptbr.CheckFailed=Não foi possível iniciar a verificação de requisitos.
en.CheckFailed=Could not start the prerequisite check.
es.CheckFailed=No se pudo iniciar la comprobación de requisitos.
de.CheckFailed=Die Prüfung der Voraussetzungen konnte nicht gestartet werden.
it.CheckFailed=Impossibile avviare la verifica dei prerequisiti.
ptbr.RequirementsFailed=Falha nos requisitos. Confira a internet e autorize a instalação. Se solicitado, reinicie o Windows e tente novamente.
en.RequirementsFailed=Prerequisite installation failed. Check your internet connection and approve installation. If requested, restart Windows and try again.
es.RequirementsFailed=Error al instalar los requisitos. Comprueba la conexión a Internet y autoriza la instalación. Si se solicita, reinicia Windows e inténtalo de nuevo.
de.RequirementsFailed=Installation der Voraussetzungen fehlgeschlagen. Prüfe die Internetverbindung und genehmige die Installation. Starte Windows bei Bedarf neu und versuche es erneut.
it.RequirementsFailed=Installazione dei prerequisiti non riuscita. Controlla la connessione Internet e autorizza l’installazione. Se richiesto, riavvia Windows e riprova.
[Files]
Source: "Dependencias.ps1"; Flags: dontcopy
Source: "dist-setup\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{autoprograms}\ZapDuo"; Filename: "{app}\ZapDuo.exe"
Name: "{autodesktop}\ZapDuo"; Filename: "{app}\ZapDuo.exe"
[Run]
Filename: "{app}\ZapDuo.exe"; Description: "{cm:LaunchZapDuo}"; Flags: nowait postinstall skipifsilent
[Registry]
; Save the chosen language even if the user does not launch ZapDuo after setup.
Root: HKCU; Subkey: "Software\ZapDuo"; ValueType: string; ValueName: "PendingInstallerLanguage"; ValueData: "{cm:AppLanguage}"; Flags: uninsdeletevalue; Check: ShouldWriteLanguage
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "ZapDuo"; Flags: uninsdeletevalue; ValueType: none

[Code]
function ShouldWriteLanguage: Boolean;
begin
  { Interactive installations use the explicit choice; silent upgrades preserve existing preferences. }
  Result := (not WizardSilent) or ((not FileExists(ExpandConstant('{localappdata}\ZapDuo\config.json'))) and (not FileExists(ExpandConstant('{localappdata}\MultiZap\config.json'))) and (not FileExists(ExpandConstant('{localappdata}\ZapDuo\config.json.bak'))) and (not FileExists(ExpandConstant('{localappdata}\MultiZap\config.json.bak'))));
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var Code: Integer;
begin
  Result := '';
  ExtractTemporaryFile('Dependencias.ps1');
  WizardForm.StatusLabel.Caption := CustomMessage('CheckRequirements');
  if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'), '-NoProfile -ExecutionPolicy Bypass -File "' + ExpandConstant('{tmp}\Dependencias.ps1') + '"', '', SW_SHOW, ewWaitUntilTerminated, Code) then
    Result := CustomMessage('CheckFailed')
  else if Code <> 0 then
    Result := CustomMessage('RequirementsFailed');
end;
