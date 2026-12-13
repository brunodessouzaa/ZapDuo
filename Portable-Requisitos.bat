@echo off
cd /d "%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Dependencias.ps1" -Portable
if errorlevel 1 (echo Falha ao instalar WebView2. & pause & exit /b 1)
start "" "%~dp0ZapDuo.exe"
