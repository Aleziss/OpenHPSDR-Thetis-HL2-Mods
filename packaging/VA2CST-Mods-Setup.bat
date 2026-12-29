@echo off
rem VA2CST Mods - installs the mods in Thetis HL2 (MI0BOT), or puts the original files back
rem Double-click it. If Thetis is not in the usual folder, a window asks for the folder
rem (it can also be dropped on this file).
setlocal EnableExtensions DisableDelayedExpansion

rem ============================ THE ONLY LIST OF FILES ============================
rem REPLACE: files of the original Thetis that the mods replace (saved first)
rem ADD    : files that do not exist in the original Thetis (removed when going back)
rem make-release.ps1 reads these two lines to build the zip. No spaces in file names.
set "REPLACE=Thetis.exe wdsp.dll ChannelMaster.dll Midi2Cat.dll CATStructs.xml"
set "ADD=Thetis_RAC_BP.xml"
rem ================================================================================

set "MODS=Mods @MODVERSION@"
set "SELF=%~f0"
set "SRC=%~dp0"
set "DEST=%~1"
set "ELEVATED=%~2"
if not defined DEST set "DEST=%ProgramFiles%\OpenHPSDR\Thetis-HL2"

echo.
echo  Thetis HL2 - VA2CST %MODS%
echo  =====================================
echo.

rem --- Thetis is not there: ask for its folder, until it is found or the user cancels
:find
if exist "%DEST%\Thetis.exe" goto :found
echo  Thetis was not found in:
echo    %DEST%
echo  Choose the folder that contains Thetis.exe in the window that opens...
echo.
set "PICK="
for /f "usebackq delims=" %%D in (`powershell -NoProfile -STA -ExecutionPolicy Bypass -Command "Add-Type -AssemblyName System.Windows.Forms; $w = New-Object System.Windows.Forms.Form; $w.TopMost = $true; $d = New-Object System.Windows.Forms.FolderBrowserDialog; $d.Description = 'Choose the folder that contains Thetis.exe'; $d.ShowNewFolderButton = $false; if ($d.ShowDialog($w) -eq 'OK') { $d.SelectedPath }"`) do set "PICK=%%D"
if not defined PICK goto :nothetis
set "DEST=%PICK%"
goto :find

:found
set "BAK=%DEST%\VA2CST_backup"
set "INFO=%BAK%\_info"

tasklist /FI "IMAGENAME eq Thetis.exe" 2>nul | find /I "Thetis.exe" >nul
if not errorlevel 1 goto :running

rem --- write access
(echo test>"%DEST%\va2cst_test.tmp") 2>nul
if not exist "%DEST%\va2cst_test.tmp" goto :elevate
del /Q "%DEST%\va2cst_test.tmp" >nul 2>&1

rem --- what is installed now?
set "STATE=original, or modified by hand (no VA2CST backup)"
if not exist "%BAK%\Thetis.exe" goto :menu
set "STATE=VA2CST Mods"
if exist "%INFO%\version.txt" set /p STATE=<"%INFO%\version.txt"
rem Size and date only (a copy keeps the date): "fc" would take minutes on two different versions
set "ID1="
set "ID2="
for %%A in ("%BAK%\Thetis.exe") do set "ID1=%%~zA %%~tA"
for %%A in ("%DEST%\Thetis.exe") do set "ID2=%%~zA %%~tA"
if "%ID1%"=="%ID2%" set "STATE=original"

:menu
echo  Thetis folder : %DEST%
echo  Installed now : %STATE%
echo.
echo    1 = Install the VA2CST %MODS%
echo    2 = Put the original Thetis back
echo    3 = Quit
echo.
echo  Your settings are never changed. A backup of your database is still a good idea.
echo.
set "ANSWER="
set /p "ANSWER= Your choice (1, 2 or 3): "
echo.
if "%ANSWER%"=="1" goto :install
if "%ANSWER%"=="2" goto :restore
echo  Nothing was changed.
set "RC=0"
goto :end

rem ====================================================================== install
:install
set "MISSING="
for %%F in (%REPLACE% %ADD%) do if not exist "%SRC%%%F" set "MISSING=%%F"
if defined MISSING goto :missing

rem --- the installed Thetis must be the version these files were made for
set "VNEW="
set "VOLD="
set "VBAK="
call :version "%SRC%Thetis.exe" VNEW
call :version "%DEST%\Thetis.exe" VOLD
if not defined VNEW goto :noversion
if not defined VOLD goto :noversion
if not "%VNEW%"=="%VOLD%" goto :wrongversion

rem --- a backup made for another version of Thetis is put aside, not used
if not exist "%BAK%\Thetis.exe" goto :backup
call :version "%BAK%\Thetis.exe" VBAK
if "%VBAK%"=="%VOLD%" goto :backup
ren "%BAK%" "VA2CST_backup_%VBAK%_%RANDOM%"
if exist "%BAK%\Thetis.exe" goto :backupfailed

rem --- save each original once. A file that is new in the list is added to the backup,
rem     a file already saved is never overwritten
:backup
if not exist "%BAK%" md "%BAK%"
if not exist "%INFO%\added" md "%INFO%\added"
set "BAD="
for %%F in (%REPLACE%) do if not exist "%BAK%\%%F" call :backupone "%%F"
if defined BAD goto :backupfailed
for %%F in (%REPLACE%) do if not exist "%BAK%\%%F" set "BAD=%%F"
if defined BAD goto :backupfailed
for %%F in (%ADD%) do >"%INFO%\added\%%F" echo added by the VA2CST Mods
echo  Original files: saved in VA2CST_backup.

set "BAD="
for %%F in (%REPLACE% %ADD%) do copy /Y "%SRC%%%F" "%DEST%\%%F" >nul 2>&1
for %%F in (%REPLACE% %ADD%) do call :same "%SRC%%%F" "%DEST%\%%F"
if defined BAD goto :copyfailed
>"%INFO%\version.txt" echo VA2CST %MODS%
echo  New files: installed.
echo.
echo  Done. The title bar of Thetis now shows "+ %MODS% (VA2CST)".
echo  To go back, run this file again and choose 2.
set "RC=0"
goto :end

rem ====================================================================== restore
:restore
if not exist "%BAK%\Thetis.exe" goto :nobackup
call :putback
if defined BAD goto :restorefailed
if not exist "%INFO%\added" goto :removebackup
pushd "%INFO%\added"
for %%F in (*) do if exist "%DEST%\%%F" del /Q "%DEST%\%%F"
popd
:removebackup
rd /S /Q "%BAK%"
echo  Done. The original Thetis is back.
set "RC=0"
goto :end

rem ====================================================================== helpers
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
if exist "%BAK%\%~1.tmp" del /Q "%BAK%\%~1.tmp"
copy /Y "%FROM%" "%BAK%\%~1.tmp" >nul 2>&1
call :same "%FROM%" "%BAK%\%~1.tmp"
if not defined BAD ren "%BAK%\%~1.tmp" "%~1"
if exist "%BAK%\%~1.tmp" del /Q "%BAK%\%~1.tmp"
exit /b 0

:same
rem Sets BAD when the files %1 and %2 are not identical. The size is checked first:
rem "fc" is fast on identical files but very slow on files with many differences
if not "%~z1"=="%~z2" set "BAD=%~nx2"
if not "%~z1"=="%~z2" exit /b 0
fc /B "%~1" "%~2" >nul 2>&1
if errorlevel 1 set "BAD=%~nx2"
exit /b 0

:putback
rem Puts back everything found in the backup
set "BAD=VA2CST_backup"
pushd "%BAK%"
if errorlevel 1 exit /b 1
set "BAD="
set "DONE="
for %%F in (*) do copy /Y "%%F" "%DEST%\%%F" >nul 2>&1
for %%F in (*) do call :same "%BAK%\%%F" "%DEST%\%%F"
for %%F in (*) do set "DONE=%%F"
if not defined DONE set "BAD=VA2CST_backup"
popd
rem The main program is checked once more: the backup is deleted after this
if not defined BAD call :same "%BAK%\Thetis.exe" "%DEST%\Thetis.exe"
exit /b 0

rem ===================================================================== messages
:missing
echo  ERROR: %MISSING% is not next to this file.
echo  Extract the whole zip into a folder first, then start again from that folder.
goto :fail
:nothetis
echo  No folder was chosen. Nothing was changed.
echo  If Thetis HL2 from MI0BOT is not installed yet, install it first.
goto :fail
:running
echo  ERROR: Thetis is running. Close it, then start again.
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
echo  Start again and answer Yes when Windows asks for permission.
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
:nobackup
echo  ERROR: there is no backup of the original files in:
echo    %BAK%
echo  Nothing was changed. If you need the original Thetis, install it again from MI0BOT.
goto :fail
:backupfailed
echo  ERROR: the original files could not all be saved. The Thetis files were not changed.
goto :fail
:copyfailed
echo  ERROR: %BAD% could not be copied. Putting the original files back...
call :putback
if defined BAD echo  WARNING: %BAD% could not be put back. The originals are in VA2CST_backup.
echo  Check that Thetis is closed, then try again.
goto :fail
:restorefailed
echo  ERROR: %BAD% could not be put back. The backup was kept in VA2CST_backup.
echo  Check that Thetis is closed, then try again.
goto :fail

:fail
set "RC=1"
:end
echo.
pause
exit /b %RC%
