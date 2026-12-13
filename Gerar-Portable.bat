@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || goto erro
set "OUT=dist-portable"
set "SELF=true"
set "NAME=ZapDuo-2.5.0-Portable-x64.zip"
set "LITE="
if /i "%~1"=="lite" (
  set "OUT=dist-portable-lite"
  set "SELF=false"
  set "NAME=ZapDuo-2.5.0-Portable-Lite-x64.zip"
  set "LITE=1"
)
if exist "%OUT%" rmdir /s /q "%OUT%"
if exist "%OUT%" goto erro
dotnet publish ZapDuo.csproj -c Release -r win-x64 --self-contained %SELF% -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=false -p:DebugType=None -p:DebugSymbols=false -o "%OUT%"
if errorlevel 1 goto erro
for %%F in (LICENSE THIRD-PARTY-NOTICES.txt COPYRIGHT.md) do (
 copy /y "%%F" "%OUT%\%%F" >nul || goto erro
)
type nul > "%OUT%\portable.flag"
copy /y Dependencias.ps1 "%OUT%\Dependencias.ps1" >nul || goto erro
if defined LITE (
 copy /y Portable-Lite-Requisitos.bat "%OUT%\Verificar-Requisitos.bat" >nul || goto erro
 copy /y LEIA-ME-PORTABLE-LITE.txt "%OUT%\LEIA-ME.txt" >nul || goto erro
) else (
 copy /y Portable-Requisitos.bat "%OUT%\Verificar-Requisitos.bat" >nul || goto erro
 copy /y LEIA-ME-PORTABLE.txt "%OUT%\LEIA-ME.txt" >nul || goto erro
)
if not exist distribuicao mkdir distribuicao
powershell -NoProfile -Command "$ErrorActionPreference='Stop'; Compress-Archive -Path '%OUT%\*' -DestinationPath 'distribuicao\%NAME%' -Force"
if errorlevel 1 goto erro
echo Pacote criado: distribuicao\%NAME%
pause
exit /b 0
:erro
echo Falha. Confira o SDK .NET 10 e as mensagens acima.
pause
exit /b 1
