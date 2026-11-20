<#
.SYNOPSIS
    Permet de basculer instantanément entre la base de données vide et la base réaliste.
#>
param(
    [ValidateSet("vide", "realiste")]
    [string]$Mode
)

$targetPath = Join-Path $PSScriptRoot "..\..\src\03_FRONTEND_CITOYEN\EngagementCitoyen.db"

if (-not $Mode) {
    Write-Host "======================================================================" -ForegroundColor Cyan
    Write-Host "   GESTIONNAIRE DE BASE DE DONNÉES - PROJET ENGAGEMENT CITOYEN (V3R)  " -ForegroundColor Cyan
    Write-Host "======================================================================" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "1 - Activer la BASE VIDE (Schéma propre + comptes d'accès)" -ForegroundColor Yellow
    Write-Host "2 - Activer la BASE AVEC DONNÉES RÉALISTES (Trois-Rivières)" -ForegroundColor Green
    Write-Host "Q - Quitter"
    Write-Host ""
    $choix = Read-Host "Votre choix (1 ou 2)"
    if ($choix -eq "1") { $Mode = "vide" }
    elseif ($choix -eq "2") { $Mode = "realiste" }
    else { return }
}

if ($Mode -eq "vide") {
    $source = Join-Path $PSScriptRoot "EngagementCitoyen_vide.db"
    Copy-Item -Path $source -Destination $targetPath -Force
    Write-Host "[SUCCÈS] La BASE VIDE est maintenant active dans l'application !" -ForegroundColor Yellow
}
elseif ($Mode -eq "realiste") {
    $source = Join-Path $PSScriptRoot "EngagementCitoyen_donnees_realistes.db"
    Copy-Item -Path $source -Destination $targetPath -Force
    Write-Host "[SUCCÈS] La BASE AVEC DONNÉES RÉALISTES est maintenant active dans l'application !" -ForegroundColor Green
}
