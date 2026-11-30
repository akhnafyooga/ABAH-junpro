# Builds the ABAH release: one self-contained ABAH.exe that connects to the hosted
# Supabase database, plus a ZIP with the EXE and the user documentation.
#
#   powershell -NoProfile -File .\scripts\Publish-ABAH.ps1
#
# Requires scripts/supabase.local.txt (untracked) holding the abah_app connection string.
param([string]$Output = 'artifacts')
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
$secret = Join-Path $PSScriptRoot 'supabase.local.txt'
if (!(Test-Path -LiteralPath $secret) -or -not (Get-Content -LiteralPath $secret -Raw).Trim()) {
    throw "Create scripts/supabase.local.txt with the abah_app connection string first. See README > Maintainers."
}

$root = [System.IO.Path]::GetFullPath((Join-Path $repo $Output))
$stage = Join-Path $root 'ABAH-win-x64'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage -Force | Out-Null
$build = Join-Path $root ('build-' + [guid]::NewGuid().ToString('N'))

dotnet publish (Join-Path $repo 'src/ABAH.Desktop/ABAH.Desktop.csproj') -c Release -r win-x64 `
    --self-contained true -o $build `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true -p:DebugType=none `
    -p:RestoreSources=https://api.nuget.org/v3/index.json
if ($LASTEXITCODE) { throw 'ABAH publish failed.' }

Copy-Item (Join-Path $build 'ABAH.Desktop.exe') (Join-Path $stage 'ABAH.exe')
Remove-Item $build -Recurse -Force
Copy-Item (Join-Path $repo 'README.md') $stage
Copy-Item (Join-Path $repo 'docs') $stage -Recurse

$zip = Join-Path $root 'ABAH-win-x64.zip'
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -Force
$exe = Get-Item (Join-Path $stage 'ABAH.exe')
Write-Host ("EXE: {0} ({1:N1} MB)" -f $exe.FullName, ($exe.Length / 1MB))
Write-Host "ZIP: $zip"
