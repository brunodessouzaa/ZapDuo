@echo off
setlocal
cd /d "%~dp0"
if not exist "dist\ZapDuo.exe" (echo Execute Compilar.bat primeiro. & pause & exit /b 1)
tasklist /fi "imagename eq ZapDuo.exe" | find /i "ZapDuo.exe" >nul && (echo Feche o ZapDuo pela bandeja antes de instalar. & pause & exit /b 1)
set "DEST=%LOCALAPPDATA%\Programs\ZapDuo"
if not exist "%DEST%\ZapDuo.exe" if exist "%LOCALAPPDATA%\Programs\MultiZap\ZapDuo.exe" set "DEST=%LOCALAPPDATA%\Programs\MultiZap"
mkdir "%DEST%" 2>nul
xcopy "dist\*" "%DEST%\" /E /I /Y >nul
if errorlevel 1 (echo Falha ao copiar. & pause & exit /b 1)
powershell -NoProfile -Command "$w=New-Object -ComObject WScript.Shell; $s=$w.CreateShortcut([IO.Path]::Combine([Environment]::GetFolderPath('Programs'),'ZapDuo.lnk')); $s.TargetPath=Join-Path $env:DEST 'ZapDuo.exe'; $s.WorkingDirectory=$env:DEST; $s.Save(); $s=$w.CreateShortcut([IO.Path]::Combine([Environment]::GetFolderPath('Desktop'),'ZapDuo.lnk')); $s.TargetPath=Join-Path $env:DEST 'ZapDuo.exe'; $s.WorkingDirectory=$env:DEST; $s.Save()"
if errorlevel 1 (echo Falha ao criar atalhos. & pause & exit /b 1)
start "" "%DEST%\ZapDuo.exe"
