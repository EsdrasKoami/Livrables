$dir = 'c:\Lab\ProjetV3R\Projet-V3R\src'
$files = Get-ChildItem -Path $dir -Recurse -Include *.cs,*.razor

foreach ($file in $files) {
    $content = Get-Content $file.FullName -Raw
    if ($content -match '\bActivity\b') {
        if ($file.Name -eq 'Error.razor' -or $file.Name -match 'System.Diagnostics') {
            continue
        }
        $newContent = $content -replace '\bActivity\b', 'ActiviteAffichage'
        Set-Content -Path $file.FullName -Value $newContent -NoNewline
        Write-Host "Updated $($file.Name)"
    }
}

Rename-Item -Path "c:\Lab\ProjetV3R\Projet-V3R\src\03_FRONTEND_CITOYEN\Models\Activity.cs" -NewName "ActiviteAffichage.cs"
