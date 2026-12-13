@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Instale o SDK .NET 10: https://dotnet.microsoft.com/download/dotnet/10.0 & pause & exit /b 1)
dotnet publish ZapDuo.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "%~dp0dist"
if errorlevel 1 (echo Falha na compilacao. & pause & exit /b 1)
echo Executavel criado em dist\ZapDuo.exe
pause
