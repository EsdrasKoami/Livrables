# Script de préparation de l'archive de remise Léa
# Conforme aux directives du professeur (Projet d'Intégration I - A2026)

param(
    [string]$DestinationZip = "Livrables_Remise_Projet_V3R.zip"
)

$ErrorActionPreference = "Stop"
Write-Host "--- Préparation de l'archive de remise Léa ---" -ForegroundColor Cyan

# Nettoyage des dossiers temporaires
$repoRoot = (Get-Item $PSScriptRoot).Parent.FullName
Set-Location $repoRoot

$tempDir = Join-Path $env:TEMP "Remise_V3R_$(Get-Random)"
if (Test-Path $tempDir) { Remove-Item -Recurse -Force $tempDir }
New-Item -ItemType Directory -Path $tempDir | Out-Null

Write-Host "1. Copie des livrables documentaires et bases de données..." -ForegroundColor Yellow
$destLivrables = Join-Path $tempDir "Livrables_Remise"
Copy-Item -Recurse "Livrables_Remise" $destLivrables

Write-Host "2. Copie du code source propre (sans bin/obj)..." -ForegroundColor Yellow
$destSrc = Join-Path $tempDir "src"
New-Item -ItemType Directory -Path $destSrc | Out-Null

Get-ChildItem -Path "src" -Directory | ForEach-Object {
    $dirName = $_.Name
    $targetProjectDir = Join-Path $destSrc $dirName
    Copy-Item -Recurse $_.FullName $targetProjectDir

    # Supprimer les artefacts de compilation
    Get-ChildItem -Path $targetProjectDir -Include "bin", "obj" -Directory -Recurse | ForEach-Object {
        Remove-Item -Recurse -Force $_.FullName
    }
}

# Copier le fichier de solution et README principal
Copy-Item "EngagementCitoyen.sln" $tempDir
if (Test-Path "README.md") { Copy-Item "README.md" $tempDir }

Write-Host "3. Création de l'archive ZIP officielle : $DestinationZip..." -ForegroundColor Yellow
$destZipPath = Join-Path $repoRoot $DestinationZip
if (Test-Path $destZipPath) { Remove-Item -Force $destZipPath }

Compress-Archive -Path "$tempDir\*" -DestinationPath $destZipPath -CompressionLevel Optimal

# Nettoyage du répertoire temporaire
Remove-Item -Recurse -Force $tempDir

$tailleMo = [math]::Round(((Get-Item $destZipPath).Length / 1MB), 2)
Write-Host "Archive créée avec succès : $DestinationZip ($tailleMo Mo)" -ForegroundColor Green
Write-Host "Ce fichier est prêt à être téléversé directement sur Léa !" -ForegroundColor Cyan
