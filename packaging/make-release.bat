@echo off
rem VA2CST - double-click after "Rebuild Solution" (Release / x64) to make the zip for GitHub
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0make-release.ps1"
echo.
pause
