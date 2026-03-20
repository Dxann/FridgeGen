$ErrorActionPreference = 'Stop'

$out = Join-Path (Get-Location) 'code-listing.txt'

try {
  $probe = [System.IO.File]::Open($out, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
  $probe.Close()
} catch {
  $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
  $out = Join-Path (Get-Location) ("code-listing-$stamp.txt")
  $probe = [System.IO.File]::Open($out, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write, [System.IO.FileShare]::None)
  $probe.Close()
}

function Add-File {
  param(
    [Parameter(Mandatory=$true)][string]$Path
  )

  Add-Content -Path $out -Value ('FILE: ' + $Path) -Encoding utf8
  Add-Content -Path $out -Value (Get-Content -LiteralPath $Path -Raw -Encoding utf8) -Encoding utf8
  Add-Content -Path $out -Value "`r`n`r`n" -Encoding utf8
}

$files = @()

# Root-level important files
$files += Get-ChildItem -Path '.' -File -Include *.sln,*.md,*.yml,*.yaml,*.ps1,*.puml,*.svg

# Backend (C#)
$files += Get-ChildItem -Path '.\FridgeGen.API' -Recurse -File -Include *.cs,*.csproj,*.json
$files += Get-ChildItem -Path '.\FridgeGen.Application' -Recurse -File -Include *.cs,*.csproj
$files += Get-ChildItem -Path '.\FridgeGen.Domain' -Recurse -File -Include *.cs,*.csproj
$files += Get-ChildItem -Path '.\FridgeGen.Infrastructure' -Recurse -File -Include *.cs,*.csproj

# Frontend (React + TS)
$files += Get-ChildItem -Path '.\frontend' -Recurse -File -Include *.ts,*.tsx,*.css,*.html,*.json,*.config.js,*.conf,*.dockerfile,Dockerfile,nginx.conf,vite.config.ts

$files = $files | Where-Object {
  $_.FullName -notmatch '\\(bin|obj|node_modules|dist|build|coverage|\.vs|\.git|\.cursor|\.windsurf|\.vscode)\\' -and
  $_.FullName -notmatch '\\frontend\\node_modules\\' -and
  $_.FullName -notmatch '\\FridgeGen\.API\\uploads\\' -and
  $_.FullName -notmatch '\\(publish|artifacts)\\' -and
  $_.Name -notmatch '^appsettings\..*\.json$' -and
  $_.Name -notmatch '^appsettings\.json$' -and
  $_.Name -notmatch '^launchSettings\.json$' -and
  $_.Name -notmatch '^\.env(\..+)?$' -and
  $_.Name -notmatch '\.(log|tmp|bak)$'
}

$files = $files | Sort-Object FullName

foreach ($f in $files) {
  Add-File -Path $f.FullName
}

Write-Host "Created: $out"
