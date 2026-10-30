with open('Projet-V3R/src/04_ADMIN_ET_INTEGRATIONS/Services/ServiceAdminActivites.cs', 'r', encoding='utf-8') as f:
    c = f.read()

target = '''    public async Task<List<ActiviteAffichage>> ObtenirToutesLesActivitesAsync()
    {
        return await _context.Activites
            .AsNoTracking()
            .OrderBy(a => a.DateHeure)
            .Select(a => new ActiviteAffichage
            {
                Id = a.Id,
                Titre = a.Titre,
                Date = a.DateHeure,
                DateFin = a.DateFin,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee)
            })
            .ToListAsync();
    }'''

replacement = '''    public async Task<List<ActiviteAffichage>> ObtenirToutesLesActivitesAsync()
    {
        var elements = await _context.Activites
            .AsNoTracking()
            .OrderBy(a => a.DateHeure)
            .Select(a => new
            {
                a.Id,
                a.Titre,
                a.Description,
                Date = a.DateHeure,
                a.DateFin,
                Adresse = a.Lieu,
                a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee),
                ImageUrl = a.ImageRef ?? string.Empty,
                TagsRaw = a.Tags ?? string.Empty
            })
            .ToListAsync();

        return elements.Select(a => new ActiviteAffichage
        {
            Id = a.Id,
            Titre = a.Titre,
            Description = a.Description,
            Date = a.Date,
            DateFin = a.DateFin,
            Adresse = a.Adresse,
            CapaciteMax = a.CapaciteMax,
            InscriptionsCount = a.InscriptionsCount,
            ImageUrl = a.ImageUrl,
            Tags = string.IsNullOrWhiteSpace(a.TagsRaw)
                ? new List<string>()
                : a.TagsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim()).ToList()
        }).ToList();
    }'''

# Replace normalized line endings
c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found in ServiceAdminActivites.cs"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/04_ADMIN_ET_INTEGRATIONS/Services/ServiceAdminActivites.cs', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated ServiceAdminActivites.cs successfully")

