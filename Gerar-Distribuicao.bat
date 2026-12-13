@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || goto erro
set "ISCC=%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%ProgramFiles%\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" set "ISCC=%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
if not exist "%ISCC%" goto erro
for %%D in (dist-setup dist-portable) do if exist "%%D" rmdir /s /q "%%D"
dotnet publish ZapDuo.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=false -o dist-setup
if errorlevel 1 goto erro
dotnet publish ZapDuo.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false -p:DebugType=None -p:DebugSymbols=false -o dist-portable
if errorlevel 1 goto erro
for %%D in (dist-setup dist-portable) do (
 for %%F in (LICENSE THIRD-PARTY-NOTICES.txt COPYRIGHT.md) do (
  copy /y "%%F" "%%D\%%F" >nul || goto erro
 )
)
 type nul > dist-portable\portable.flag
copy /y Dependencias.ps1 dist-portable\Dependencias.ps1 >nul
copy /y Portable-Requisitos.bat dist-portable\Verificar-Requisitos.bat >nul
copy /y LEIA-ME-PORTABLE.txt dist-portable\LEIA-ME.txt >nul
"%ISCC%" ZapDuo.iss
if errorlevel 1 goto erro
if not exist distribuicao mkdir distribuicao
copy /y installer\ZapDuo-2.5.0-Setup-x64.exe distribuicao\ >nul
if errorlevel 1 goto erro
powershell -NoProfile -Command "$ErrorActionPreference='Stop'; Compress-Archive -Path 'dist-portable\*' -DestinationPath 'distribuicao\ZapDuo-2.5.0-Portable-x64.zip' -Force"
if errorlevel 1 goto erro
echo Arquivos finais em distribuicao.
pause
exit /b 0
:erro
echo Falha. Confira .NET SDK 10, Inno Setup 6 e as mensagens acima.
pause
exit /b 1
