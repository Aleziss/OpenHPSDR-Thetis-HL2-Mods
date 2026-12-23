@echo off
rem VA2CST Mods - puts back the original Thetis HL2 (MI0BOT) files saved by install.bat
rem Usage: uninstall.bat                      default folder
rem        uninstall.bat "D:\another folder"  another Thetis folder
setlocal EnableExtensions DisableDelayedExpansion
set "SELF=%~f0"
set "ELEVATED=%~2"
set "DEST=%~1"
if not defined DEST set "DEST=%ProgramFiles%\OpenHPSDR\Thetis-HL2"
set "BAK=%DEST%\VA2CST_backup"
set "FILES=Thetis.exe wdsp.dll ChannelMaster.dll Midi2Cat.dll CATStructs.xml"

echo.
echo  Thetis HL2 - remove the VA2CST Mods
echo  ===================================
echo.

set "MISSING="
for %%F in (%FILES%) do if not exist "%BAK%\%%F" set "MISSING=%%F"
if defined MISSING goto :nobackup

tasklist /FI "IMAGENAME eq Thetis.exe" 2>nul | find /I "Thetis.exe" >nul
if not errorlevel 1 goto :running

(echo test>"%DEST%\va2cst_test.tmp") 2>nul
if not exist "%DEST%\va2cst_test.tmp" goto :elevate
del /Q "%DEST%\va2cst_test.tmp" >nul 2>&1

echo  Thetis folder : %DEST%
echo.
set "ANSWER="
set /p "ANSWER= Put the original Thetis files back? (Y/N) "
if /I "%ANSWER%"=="Y" goto :accepted
goto :cancel

:accepted
echo.

set "BAD="
for %%F in (%FILES%) do copy /Y "%BAK%\%%F" "%DEST%\%%F" >nul 2>&1
for %%F in (%FILES%) do call :same "%BAK%\%%F" "%DEST%\%%F"
if defined BAD goto :copyfailed
if exist "%DEST%\Thetis_RAC_BP.xml" del /Q "%DEST%\Thetis_RAC_BP.xml"
rd /S /Q "%BAK%"
echo  Done. The original Thetis is back. Your settings were not changed.
set "RC=0"
goto :end

:same
rem Sets BAD when the files %1 and %2 are not identical
fc /B "%~1" "%~2" >nul 2>&1
if errorlevel 1 set "BAD=%~nx2"
exit /b 0

:nobackup
echo  ERROR: no complete backup was found in:
echo    %BAK%
echo  Nothing was changed. To get the original files back, reinstall Thetis HL2 from MI0BOT.
goto :fail
:running
echo  ERROR: Thetis is running. Close it, then run uninstall.bat again.
goto :fail
:elevate
rem Program Files is protected: start again as administrator (Windows asks the user)
if "%ELEVATED%"=="elevated" goto :noadmin
echo  Windows will ask for permission to change the Thetis folder: answer Yes.
echo  The rest continues in a new window.
powershell -NoProfile -ExecutionPolicy Bypass -Command "$q = [string][char]34; $a = '/c ' + $q + $q + $env:SELF + $q + ' ' + $q + $env:DEST + $q + ' elevated' + $q; try { Start-Process -FilePath $env:ComSpec -ArgumentList $a -Verb RunAs -ErrorAction Stop; exit 0 } catch { exit 1 }"
if errorlevel 1 goto :noadmin
exit /b 0
:noadmin
echo  ERROR: Windows does not allow writing in:
echo    %DEST%
echo  Right-click uninstall.bat and choose "Run as administrator".
goto :fail
:cancel
echo  Cancelled. Nothing was changed.
goto :fail
:copyfailed
echo  ERROR: %BAD% could not be copied. The backup was kept in VA2CST_backup.
echo  Check that Thetis is closed, then try again.
goto :fail

:fail
set "RC=1"
:end
echo.
pause
exit /b %RC%
