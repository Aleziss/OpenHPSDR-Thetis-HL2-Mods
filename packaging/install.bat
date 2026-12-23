@echo off
rem VA2CST Mods - installer script
rem Replaces 5 files of an existing Thetis HL2 (MI0BOT) installation and adds the RAC band plan.
rem The original files are kept in the folder VA2CST_backup, uninstall.bat puts them back.
rem Usage: install.bat                      default folder
rem        install.bat "D:\another folder"  another Thetis folder
setlocal EnableExtensions DisableDelayedExpansion
set "SELF=%~f0"
set "ELEVATED=%~2"
set "SRC=%~dp0"
set "DEST=%~1"
if not defined DEST set "DEST=%ProgramFiles%\OpenHPSDR\Thetis-HL2"
set "BAK=%DEST%\VA2CST_backup"
set "FILES=Thetis.exe wdsp.dll ChannelMaster.dll Midi2Cat.dll CATStructs.xml"

echo.
echo  Thetis HL2 - VA2CST Mods installer
echo  ==================================
echo.

rem --- the new files must be next to this script
set "MISSING="
for %%F in (%FILES% Thetis_RAC_BP.xml) do if not exist "%SRC%%%F" set "MISSING=%%F"
if defined MISSING goto :missing

rem --- the Thetis folder
if not exist "%DEST%\Thetis.exe" goto :nothetis

rem --- Thetis must be closed
tasklist /FI "IMAGENAME eq Thetis.exe" 2>nul | find /I "Thetis.exe" >nul
if not errorlevel 1 goto :running

rem --- write access
(echo test>"%DEST%\va2cst_test.tmp") 2>nul
if not exist "%DEST%\va2cst_test.tmp" goto :elevate
del /Q "%DEST%\va2cst_test.tmp" >nul 2>&1

rem --- the installed Thetis must be the version these files were made for
set "VNEW="
set "VOLD="
set "VBAK="
call :version "%SRC%Thetis.exe" VNEW
call :version "%DEST%\Thetis.exe" VOLD
if not defined VNEW goto :noversion
if not defined VOLD goto :noversion
if not "%VNEW%"=="%VOLD%" goto :wrongversion

echo  Thetis folder : %DEST%
echo  Version       : %VOLD%
echo.
echo  The original files will be kept in the folder VA2CST_backup.
echo  Your settings are not changed. A backup of your database is still a good idea.
echo.
set "ANSWER="
set /p "ANSWER= Install the VA2CST Mods in this folder? (Y/N) "
if /I "%ANSWER%"=="Y" goto :accepted
goto :cancel

:accepted
echo.

rem --- backup: made once, never overwritten by a modified version
if not exist "%BAK%\Thetis.exe" goto :makebackup
call :version "%BAK%\Thetis.exe" VBAK
if "%VBAK%"=="%VOLD%" goto :backupkept
ren "%BAK%" "VA2CST_backup_%VBAK%_%RANDOM%"
if exist "%BAK%" goto :backupfailed
goto :makebackup

:backupkept
echo  Backup of the original files: already there, kept.
goto :install

:makebackup
if exist "%BAK%.tmp" rd /S /Q "%BAK%.tmp"
md "%BAK%.tmp"
set "BAD="
for %%F in (%FILES%) do call :backupone "%%F"
if defined BAD goto :backupfailed
if exist "%BAK%" rd "%BAK%"
ren "%BAK%.tmp" "VA2CST_backup"
if not exist "%BAK%\Thetis.exe" goto :backupfailed
echo  Backup of the original files: done.

:install
set "BAD="
for %%F in (%FILES% Thetis_RAC_BP.xml) do copy /Y "%SRC%%%F" "%DEST%\%%F" >nul 2>&1
for %%F in (%FILES% Thetis_RAC_BP.xml) do call :same "%SRC%%%F" "%DEST%\%%F"
if defined BAD goto :copyfailed
echo  New files: installed.
echo.
echo  Done. Start Thetis as usual: the title bar shows "Mods" and "(VA2CST)".
echo  To go back to the original version, run uninstall.bat.
set "RC=0"
goto :end

rem ------------------------------------------------------------------ helpers
:version
rem %1 = file, %2 = variable that receives the version
set "VFILE=%~1"
for /f "usebackq delims=" %%V in (`powershell -NoProfile -ExecutionPolicy Bypass -Command "(Get-Item -LiteralPath $env:VFILE).VersionInfo.FileVersion"`) do set "%2=%%V"
exit /b 0

:backupone
rem A manual install of an earlier version left the originals as *.original (or *.org)
set "FROM=%DEST%\%~1"
if exist "%DEST%\%~1.org" set "FROM=%DEST%\%~1.org"
if exist "%DEST%\%~1.original" set "FROM=%DEST%\%~1.original"
copy /Y "%FROM%" "%BAK%.tmp\%~1" >nul 2>&1
call :same "%FROM%" "%BAK%.tmp\%~1"
exit /b 0

:same
rem Sets BAD when the files %1 and %2 are not identical
fc /B "%~1" "%~2" >nul 2>&1
if errorlevel 1 set "BAD=%~nx2"
exit /b 0

rem ------------------------------------------------------------------ messages
:missing
echo  ERROR: %MISSING% is not next to this script.
echo  Extract the whole zip into a folder first, then run install.bat from that folder.
goto :fail
:nothetis
echo  ERROR: Thetis was not found in:
echo    %DEST%
echo  Install Thetis HL2 from MI0BOT first. If it is in another folder, open a command
echo  prompt as administrator and type:  install.bat "C:\your\Thetis folder"
goto :fail
:running
echo  ERROR: Thetis is running. Close it, then run install.bat again.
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
echo  Right-click install.bat and choose "Run as administrator".
goto :fail
:noversion
echo  ERROR: the version of Thetis could not be read. Nothing was changed.
goto :fail
:wrongversion
echo  ERROR: wrong version of Thetis. Nothing was changed.
echo    Installed : %VOLD%
echo    Needed    : %VNEW%
echo  Install Thetis HL2 %VNEW% from MI0BOT first.
goto :fail
:cancel
echo  Cancelled. Nothing was changed.
goto :fail
:backupfailed
echo  ERROR: the backup could not be made. The Thetis files were not changed.
goto :fail
:copyfailed
echo  ERROR: %BAD% could not be copied. Putting the original files back...
set "BAD="
for %%F in (%FILES%) do copy /Y "%BAK%\%%F" "%DEST%\%%F" >nul 2>&1
for %%F in (%FILES%) do call :same "%BAK%\%%F" "%DEST%\%%F"
if defined BAD echo  WARNING: %BAD% could not be put back. The originals are in VA2CST_backup.
echo  Check that Thetis is closed, then try again.
goto :fail

:fail
set "RC=1"
:end
echo.
pause
exit /b %RC%
