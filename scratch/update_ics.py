with open('Projet-V3R/src/01_BACKEND_ET_DATABASE/Controllers/ActivitesController.cs', 'r', encoding='utf-8') as f:
    c = f.read()

target = 'sb.AppendLine($"LOCATION:{NettoyerTexteIcs(activite.Lieu + ", Trois-Rivières, QC")}");'
replacement = '''var lieuComplet = !string.IsNullOrEmpty(activite.Lieu) && activite.Lieu.Contains("Trois-Rivières", StringComparison.OrdinalIgnoreCase)
            ? activite.Lieu
            : $"{activite.Lieu}, Trois-Rivières, QC";
        sb.AppendLine($"LOCATION:{NettoyerTexteIcs(lieuComplet)}");'''

# Let's find target in file
if target in c:
    c = c.replace(target, replacement)
    with open('Projet-V3R/src/01_BACKEND_ET_DATABASE/Controllers/ActivitesController.cs', 'w', encoding='utf-8') as f:
        f.write(c)
    print("Success: updated ActivitesController.cs")
else:
    print("Target not found directly, checking normalized...")

