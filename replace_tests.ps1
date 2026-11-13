$dir = 'c:\Lab\ProjetV3R\Projet-V3R\src\05_TESTS'
$files = Get-ChildItem -Path $dir -Recurse -Include *.cs

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    $changed = $false
    
    if ($content -match '\bConfirmRegistration\b') { $content = $content -replace '\bConfirmRegistration\b', 'ConfirmerInscription'; $changed = $true }
    if ($content -match '\bRegisterDirect\b') { $content = $content -replace '\bRegisterDirect\b', 'InscrireDirectement'; $changed = $true }
    if ($content -match '\bCancelRegistration\b') { $content = $content -replace '\bCancelRegistration\b', 'AnnulerInscription'; $changed = $true }
    if ($content -match '\bHoldSeat\b') { $content = $content -replace '\bHoldSeat\b', 'ReserverPlace'; $changed = $true }
    if ($content -match '\bGetById\b') { $content = $content -replace '\bGetById\b', 'ObtenirParId'; $changed = $true }
    
    if ($changed) {
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Updated $($file.Name)"
    }
}
