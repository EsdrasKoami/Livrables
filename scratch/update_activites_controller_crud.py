with open('Projet-V3R/src/01_BACKEND_ET_DATABASE/Controllers/ActivitesController.cs', 'r', encoding='utf-8') as f:
    c = f.read()

target = '''        await _context.SaveChangesAsync();

        return Ok(new { message = $"L'activité #{id} a été annulée avec succès et consignée dans LogsAudit." });
    }

    // GET: api/activites/5/calendrier.ics'''

replacement = '''        await _context.SaveChangesAsync();

        return Ok(new { message = $"L'activité #{id} a été annulée avec succès et consignée dans LogsAudit." });
    }

    // PUT: api/activites/5
    // Section 5 : Modification d'activité avec vérification de capacité et journalisation LogsAudit
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Modifier(int id, [FromBody] Activite maj)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var activite = await _context.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
            return NotFound(new { message = $"Activité #{id} introuvable." });

        int inscrits = activite.Inscriptions.Count(i => i.Statut == StatutInscription.Confirmee);
        if (maj.CapaciteMax < inscrits)
        {
            return BadRequest(new { message = $"Impossible de réduire la capacité sous le nombre d'inscriptions confirmées actuelles ({inscrits})." });
        }

        activite.Titre = maj.Titre;
        activite.Description = maj.Description;
        activite.DateHeure = maj.DateHeure;
        activite.DateFin = maj.DateFin;
        activite.Lieu = maj.Lieu;
        activite.CapaciteMax = maj.CapaciteMax;
        activite.Tags = maj.Tags ?? string.Empty;
        activite.MaterielRequis = maj.MaterielRequis;
        if (!string.IsNullOrWhiteSpace(maj.ImageRef))
            activite.ImageRef = maj.ImageRef;
        activite.Latitude = maj.Latitude;
        activite.Longitude = maj.Longitude;

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Modification d'activité",
            EntiteConcernee = "Activité",
            EntiteId = id,
            Details = $"Mise à jour via API de l'activité '{activite.Titre}' (#{id}).",
            DateAction = DateTime.UtcNow,
            Auteur = "Gestionnaire"
        });

        await _context.SaveChangesAsync();
        return Ok(activite);
    }

    // DELETE: api/activites/5
    // Section 5 : Suppression définitive d'activité avec purge en cascade et journalisation LogsAudit
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Supprimer(int id)
    {
        var activite = await _context.Activites
            .Include(a => a.Inscriptions)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
            return NotFound(new { message = $"Activité #{id} introuvable." });

        var titre = activite.Titre;
        if (activite.Inscriptions.Any())
        {
            _context.Inscriptions.RemoveRange(activite.Inscriptions);
        }
        _context.Activites.Remove(activite);

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Suppression définitive d'activité",
            EntiteConcernee = "Activité",
            EntiteId = id,
            Details = $"Suppression définitive de l'activité '{titre}' (#{id}) via API.",
            DateAction = DateTime.UtcNow,
            Auteur = "Gestionnaire"
        });

        await _context.SaveChangesAsync();
        return Ok(new { message = $"L'activité '{titre}' (#{id}) a été supprimée avec succès." });
    }

    // GET: api/activites/5/calendrier.ics'''

c_norm = c.replace('\r\n', '\n')
target_norm = target.replace('\r\n', '\n')
replacement_norm = replacement.replace('\r\n', '\n')

assert target_norm in c_norm, "Target not found in ActivitesController.cs"
c_norm = c_norm.replace(target_norm, replacement_norm)

with open('Projet-V3R/src/01_BACKEND_ET_DATABASE/Controllers/ActivitesController.cs', 'w', encoding='utf-8') as f:
    f.write(c_norm.replace('\n', '\r\n'))

print("Updated ActivitesController.cs with PUT and DELETE endpoints")

