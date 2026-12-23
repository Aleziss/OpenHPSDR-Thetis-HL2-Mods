# VA2CST - makes the release zip from the last build. Reads the build, never changes it.
$ErrorActionPreference = 'Stop'

$here  = $PSScriptRoot
$root  = Split-Path $here -Parent
$build = [IO.Path]::Combine($root, 'Project Files', 'bin', 'x64', 'Release')
$title = [IO.Path]::Combine($root, 'Project Files', 'Source', 'Console', 'titlebar.cs')
$out   = Join-Path $here 'output'

function Stop-Release([string]$text) { Write-Host ''; Write-Host "  STOP: $text" -ForegroundColor Red; exit 1 }

# .NET keeps the texts of a program as UTF-16
function Test-Text([string]$content, [string]$text) {
    $latin1 = [Text.Encoding]::GetEncoding(28591)
    return $content.Contains($latin1.GetString([Text.Encoding]::Unicode.GetBytes($text)))
}

Write-Host ''
Write-Host '  VA2CST Mods - make the release zip'
Write-Host '  =================================='

# 1. All the files are there
#    The list is in VA2CST-Mods-Setup.bat, nowhere else
$setupName = 'VA2CST-Mods-Setup.bat'
$setup = Get-Content -LiteralPath (Join-Path $here $setupName) -Raw
if ($setup -notmatch '(?m)^set "REPLACE=([^"]+)"') { Stop-Release "the REPLACE list was not found in $setupName." }
$replace = $Matches[1].Trim() -split '\s+'
if ($setup -notmatch '(?m)^set "ADD=([^"]*)"') { Stop-Release "the ADD list was not found in $setupName." }
$add = @($Matches[1].Trim() -split '\s+' | Where-Object { $_ })
$files = @($replace | ForEach-Object { Join-Path $build $_ })
foreach ($a in $add) {      # added files: in packaging, or made by the build
    $p = Join-Path $here $a
    if (-not (Test-Path -LiteralPath $p)) { $p = Join-Path $build $a }
    $files += $p
}
foreach ($f in $files) { if (-not (Test-Path -LiteralPath $f)) { Stop-Release "file not found: $f`n  Build Release / x64 first (Rebuild Solution)." } }

# 2. Version, branch and commit of the source
if ((Get-Content -LiteralPath $title -Raw) -notmatch 'MOD_VERSION\s*=\s*"([^"]+)"') { Stop-Release 'MOD_VERSION not found in titlebar.cs.' }
$mod = $Matches[1]
$branch = ''; $commit = ''
$git = Join-Path $root '.git'
$head = (Get-Content -LiteralPath (Join-Path $git 'HEAD') -Raw).Trim()
if ($head -match '^ref: refs/heads/(.+)$') {
    $branch = $Matches[1]
    $ref = Join-Path $git "refs/heads/$branch"
    if (Test-Path -LiteralPath $ref) { $commit = (Get-Content -LiteralPath $ref -Raw).Trim() }
} else { $commit = $head }
if ($commit.Length -gt 7) { $commit = $commit.Substring(0, 7) }

# 3. Thetis.exe was really built from this source
$exe = Join-Path $build 'Thetis.exe'
$content = [Text.Encoding]::GetEncoding(28591).GetString([IO.File]::ReadAllBytes($exe))
if (-not (Test-Text $content "+ Mods $mod (VA2CST)")) { Stop-Release "Thetis.exe is not version `"Mods $mod`".`n  Do Rebuild Solution (Release / x64), then try again." }
if ($commit -and -not (Test-Text $content $commit)) { Stop-Release "Thetis.exe was not built from the current code ($branch $commit).`n  Do Rebuild Solution (Release / x64), then try again." }
$exeTime = (Get-Item -LiteralPath $exe).LastWriteTime
foreach ($d in ($replace | Where-Object { $_ -like '*.dll' })) {
    $age = $exeTime - (Get-Item -LiteralPath (Join-Path $build $d)).LastWriteTime
    if ([Math]::Abs($age.TotalMinutes) -gt 30) { Stop-Release "$d and Thetis.exe were not built together.`n  Do Rebuild Solution (Release / x64), then try again." }
}
$thetis = (Get-Item -LiteralPath $exe).VersionInfo.FileVersion
if (-not $thetis) { Stop-Release 'the version of Thetis.exe could not be read.' }

# 4. Release or test?
$dev = $mod.EndsWith('dev')
$name = "Thetis-v$thetis-VA2CST-Mods-" + ($mod -replace '\s+', '-')
if ($dev) { $name += "-TEST-$branch-$commit" -replace '[\\/:*?"<>|]', '-' }
elseif ($branch -ne 'main') { Stop-Release "a release is made from the branch main, not from $branch." }

# 5. The zip
$tmp = Join-Path $out 'tmp'
$zip = Join-Path $out "$name.zip"
if (Test-Path -LiteralPath $tmp) { Remove-Item -LiteralPath $tmp -Recurse -Force }
New-Item -ItemType Directory -Path $tmp -Force | Out-Null
foreach ($f in $files) { Copy-Item -LiteralPath $f -Destination $tmp }
$readme = (Get-Content -LiteralPath (Join-Path $here 'README.txt') -Raw).Replace('@MODVERSION@', $mod).Replace('@THETISVERSION@', $thetis)
[IO.File]::WriteAllText((Join-Path $tmp 'README.txt'), $readme, [Text.Encoding]::ASCII)
[IO.File]::WriteAllText((Join-Path $tmp $setupName), $setup.Replace('@MODVERSION@', $mod), [Text.Encoding]::ASCII)
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path (Join-Path $tmp '*') -DestinationPath $zip
Remove-Item -LiteralPath $tmp -Recurse -Force

Write-Host ''
Write-Host "  Version : Thetis $thetis + Mods $mod"
Write-Host "  Code    : $branch $commit"
Write-Host "  Files   : $(($replace + $add) -join ', ')"
Write-Host "  Zip     : $zip"
Write-Host "  SHA256  : $((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash)"
Write-Host ''
if ($dev) { Write-Host '  TEST version: do not publish it.' -ForegroundColor Yellow }
else      { Write-Host "  Ready for GitHub. Tag: v${thetis}_va2cst_mods_$mod" -ForegroundColor Green }
if ($env:OS -eq 'Windows_NT') { Start-Process explorer.exe "/select,`"$zip`"" }
