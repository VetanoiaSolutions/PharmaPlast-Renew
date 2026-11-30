<#
.SYNOPSIS
  Imports the WordPress catalogue into the new Pharmaplast database.
.DESCRIPTION
  Source: the WordPress database restored into PostgreSQL (ParmaWebBackup.sql -> database "pharmaweb")
          and the WordPress uploads folder (wp-content/uploads).
  Target: the new database (created/migrated automatically) and the new uploads folder served at /uploads.
  -Reset deletes the products, categories and media rows already imported and imports again
  (quote requests and contact messages are kept). Admin-uploaded media rows are deleted too.
.EXAMPLE
  ./scripts/import-wordpress.ps1 -PgPassword (Get-Content ..\.local\pg-password.txt) -Reset
#>
param(
    [Parameter(Mandatory = $true)][string]$PgPassword,
    [string]$PgHost = 'localhost',
    [int]$PgPort = 5432,
    [string]$PgUser = 'postgres',
    [string]$WordPressDb = 'pharmaweb',
    [string]$TargetDb = 'pharmaplast',
    [string]$TablePrefix = 'wpqh_',
    [string]$UploadsSource = "$env:USERPROFILE\Local Sites\pharma\app\public\wp-content\uploads",
    [string]$UploadsTarget = (Join-Path $PSScriptRoot '..\..\uploads'),
    # Files added on the live site after the local copy was taken (same folder layout). Used only when the folder exists.
    [string]$UploadsFallback = (Join-Path $PSScriptRoot '..\..\.local\live-uploads'),
    # Translations of names and texts (ar.json, fr.json, ...). Applied after the import.
    [string]$TranslationsDir = (Join-Path $PSScriptRoot '..\seed\translations'),
    [switch]$Reset,
    # Only (re)load the translation files; nothing else changes (admin edits are kept).
    [switch]$TranslationsOnly
)
$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$conn = { param($db) "Host=$PgHost;Port=$PgPort;Database=$db;Username=$PgUser;Password=$PgPassword" }

if ($TranslationsOnly) {
    dotnet run --project (Join-Path $root 'tools/Pharmaplast.WpImporter') -c Release -- --translations-only --target (& $conn $TargetDb) --translations (Resolve-Path $TranslationsDir)
    exit $LASTEXITCODE
}

$importArgs = @('--wp', (& $conn $WordPressDb), '--target', (& $conn $TargetDb),
                '--uploads-source', $UploadsSource, '--uploads-target', $UploadsTarget, '--prefix', $TablePrefix)
if ($Reset) { $importArgs += '--reset' }
if (Test-Path $UploadsFallback) { $importArgs += @('--uploads-fallback', $UploadsFallback) }
if (Test-Path $TranslationsDir) { $importArgs += @('--translations', (Resolve-Path $TranslationsDir)) }

dotnet run --project (Join-Path $root 'tools/Pharmaplast.WpImporter') -c Release -- @importArgs
exit $LASTEXITCODE
