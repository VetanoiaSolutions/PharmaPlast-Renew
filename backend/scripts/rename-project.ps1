<#
.SYNOPSIS
  Renames the template (MyApp) to your project name: folders, files, namespaces, .sln, docker/db names.
.EXAMPLE
  ./scripts/rename-project.ps1 -Name Acme.Shop
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^[A-Za-z][A-Za-z0-9]*(\.[A-Za-z][A-Za-z0-9]*)*$')]
    [string]$Name
)

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$old = 'MyApp'
$oldLower = 'myapp'
$newLower = ($Name.ToLower() -replace '\.', '_')

if ($Name -eq $old) { throw "Pick a name different from '$old'." }

$skipDirs = '\\(bin|obj|\.git|\.vs|node_modules)(\\|$)'
$textExt = '.cs', '.csproj', '.sln', '.json', '.yml', '.yaml', '.md', '.ps1', '.http', '.config', '.props', '.targets', '.gitignore', ''

# 1) file contents
Get-ChildItem $root -Recurse -File -Force |
    Where-Object { $_.FullName -notmatch $skipDirs -and $textExt -contains $_.Extension.ToLower() -and $_.Name -notin 'rename-project.ps1', 'README.md', 'GUIDE.md' } |   # (README/GUIDE are template docs: they keep the placeholder name)
    ForEach-Object {
        $raw = [System.IO.File]::ReadAllText($_.FullName)
        $new = $raw.Replace($old, $Name).Replace($oldLower, $newLower)
        if ($new -ne $raw) {
            $enc = New-Object System.Text.UTF8Encoding($raw.Length -gt 0 -and [int][char]$raw[0] -eq 0xFEFF)
            [System.IO.File]::WriteAllText($_.FullName, $new, $enc)
        }
    }

# 2) new UserSecretsId
Get-ChildItem $root -Recurse -Filter *.csproj -File | Where-Object { $_.FullName -notmatch $skipDirs } | ForEach-Object {
    $raw = [System.IO.File]::ReadAllText($_.FullName)
    $new = [regex]::Replace($raw, '<UserSecretsId>[^<]*</UserSecretsId>', "<UserSecretsId>$([guid]::NewGuid())</UserSecretsId>")
    if ($new -ne $raw) { [System.IO.File]::WriteAllText($_.FullName, $new) }
}

# 3) file + directory names (deepest first so parents are renamed last)
Get-ChildItem $root -Recurse -Force |
    Where-Object { $_.FullName -notmatch $skipDirs -and $_.Name -like "*$old*" } |
    Sort-Object { $_.FullName.Length } -Descending |
    ForEach-Object { Rename-Item -LiteralPath $_.FullName -NewName ($_.Name.Replace($old, $Name)) }

Write-Host "Renamed '$old' -> '$Name' (db/docker names: '$newLower')." -ForegroundColor Green
Write-Host "Next: dotnet build ; then follow GUIDE.md step 3." -ForegroundColor Green
