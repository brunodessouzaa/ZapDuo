@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Instale o SDK .NET 10. & pause & exit /b 1)
dotnet run --project tests\SmartMemoryPolicy.Tests.csproj -c Release
if errorlevel 1 (echo Falha nos testes. & pause & exit /b 1)
echo Testes de politica concluidos.
pause
