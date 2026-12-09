using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;
using EngagementCitoyen.Backend.Enums;
using Microsoft.AspNetCore.Authorization;

namespace EngagementCitoyen.Backend.Controllers;

[ApiController]
[Route("api/activites")]
[Route("api/activities")]
public class ActivitesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ActivitesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/activites (ou api/activities)
    [HttpGet]
    [ProducesResponseType(typeof(List<ActiviteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ObtenirTout(
        [FromQuery] int? organisationId = null,
        [FromQuery] string? orgCode = null)
    {
        var maintenant = DateTime.UtcNow;

        var query = _context.Activites.AsNoTracking();

        if (organisationId.HasValue && organisationId.Value > 0)
        {
            query = query.Where(a => a.OrganisationId == organisationId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(orgCode))
        {
            var code = orgCode.Trim().ToLower();
            query = query.Where(a => a.Organisation != null && a.Organisation.CodeSlug.ToLower() == code);
        }

        var activites = await query
            .Select(a => new
            {
                Entite = a,
                OrganisationNom = a.Organisation != null ? a.Organisation.Nom : "Ville de Trois-Rivières",
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee ||
                    (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant))
            })
            .ToListAsync();

        var dtos = activites.Select(x =>
        {
            var a = x.Entite;
            var count = x.InscriptionsCount;

            // Détermination dynamique du statut selon le dictionnaire de données
            string statutTexte;
            if (a.Statut == StatutActivite.Annulee)
            {
                statutTexte = "Annulée";
            }
            else if (a.DateFin <= maintenant || a.DateHeure <= maintenant)
            {
                statutTexte = "Passée";
            }
            else if (count >= a.CapaciteMax)
            {
                statutTexte = "Complète";
            }
            else
            {
                statutTexte = "Ouverte";
            }

            return new ActiviteDto
            {
                Id = a.Id,
                Titre = a.Titre,
                Description = a.Description,
                DateDebut = a.DateHeure,
                DateFin = a.DateFin,
                Adresse = a.Lieu,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = count,
                Statut = statutTexte,
                ImageUrl = a.ImageRef ?? string.Empty,
                Tags = a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                MaterielRequis = a.MaterielRequis,
                OrganisationId = a.OrganisationId,
                OrganisationNom = x.OrganisationNom
            };
        }).ToList();

        return Ok(dtos);
    }

    // GET: api/activites/5 (ou api/activities/5)
    // Retourne le DTO détaillé officiel (ActiviteDetailDto) selon le devis de la Ville
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ActiviteDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenirParId(int id)
    {
        var maintenant = DateTime.UtcNow;

        var item = await _context.Activites
            .AsNoTracking()
            .Include(a => a.Organisation)
            .Where(a => a.Id == id)
            .Select(a => new
            {
                Entite = a,
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee ||
                    (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant))
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound(new { message = $"Activité #{id} introuvable." });

        var a = item.Entite;
        var count = item.InscriptionsCount;

        // Disponibilité en temps réel (Capacité - Inscriptions)
        var placesRestantes = Math.Max(0, a.CapaciteMax - count);

        // Détermination du statut de l'activité
        string statutTexte;
        if (a.Statut == StatutActivite.Annulee)
        {
            statutTexte = "Annulée";
        }
        else if (a.DateFin <= maintenant || a.DateHeure <= maintenant)
        {
            statutTexte = "Passée";
        }
        else if (placesRestantes <= 0)
        {
            statutTexte = "Complète";
        }
        else
        {
            statutTexte = "Ouverte";
        }

        // Fermeture automatique 24 heures avant le début
        bool inscriptionsFermees = (a.DateHeure <= maintenant.AddHours(24)) ||
                                   placesRestantes <= 0 ||
                                   statutTexte == "Annulée" ||
                                   statutTexte == "Passée";

        var dto = new ActiviteDetailDto
        {
            Id = a.Id,
            Titre = a.Titre,
            Description = a.Description,
            DateHeure = a.DateHeure,
            Lieu = a.Lieu,
            CapaciteMax = a.CapaciteMax,
            PlacesRestantes = placesRestantes,
            Statut = statutTexte,
            ImageRef = a.ImageRef,
            Latitude = a.Latitude != 0 ? a.Latitude : 46.3432,
            Longitude = a.Longitude != 0 ? a.Longitude : -72.5429,
            MaterielRequis = a.MaterielRequis,
            OrganisationId = a.OrganisationId,
            OrganisationNom = a.Organisation?.Nom ?? "Ville de Trois-Rivières",
            InscriptionsFermees = inscriptionsFermees
        };

        return Ok(dto);
    }

    // POST: api/activites
    // Section 5 : Création d'activité avec journalisation obligatoire dans LogsAudit
    [Authorize(Policy = "GestionActivites")]
    [ValidateAntiForgeryToken]
    [HttpPost]
    [ProducesResponseType(typeof(ActiviteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Creer([FromBody] Activite activite)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        activite.Statut = StatutActivite.Ouverte;
        _context.Activites.Add(activite);

        // Section 5 : Horodatage de l'action critique dans LogsAudit
        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Création d'activité",
            EntiteConcernee = "Activité",
            EntiteId = activite.Id,
            Details = $"Création de l'activité '{activite.Titre}' au lieu '{activite.Lieu}' prévue pour le {activite.DateHeure:yyyy-MM-dd HH:mm}",
            DateAction = DateTime.UtcNow,
            Auteur = User?.Identity?.Name ?? "Gestionnaire"
        });

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenirParId), new { id = activite.Id }, activite);
    }

    // PUT: api/activites/5/annuler (et api/activities/5/cancel)
    // Section 5 : Annulation d'activité avec journalisation obligatoire dans LogsAudit
    [Authorize(Policy = "GestionActivites")]
    [ValidateAntiForgeryToken]
    [HttpPut("{id:int}/annuler")]
    [HttpPut("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Annuler(int id)
    {
        var activite = await _context.Activites.FindAsync(id);
        if (activite == null)
            return NotFound(new { message = $"Activité #{id} introuvable." });

        activite.Statut = StatutActivite.Annulee;

        // Section 5 : Horodatage de l'action critique dans LogsAudit
        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Annulation d'activité",
            EntiteConcernee = "Activité",
            EntiteId = activite.Id,
            Details = $"L'activité '{activite.Titre}' (#{activite.Id}) a été marquée comme Annulée.",
            DateAction = DateTime.UtcNow,
            Auteur = "Gestionnaire"
        });

        await _context.SaveChangesAsync();

        return Ok(new { message = $"L'activité #{id} a été annulée avec succès et consignée dans LogsAudit." });
    }

    // PUT: api/activites/5
    // Section 5 : Modification d'activité avec vérification de capacité et journalisation LogsAudit
    [Authorize(Policy = "GestionActivites")]
    [ValidateAntiForgeryToken]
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
    [Authorize(Policy = "AdministrationComplete")]
    [ValidateAntiForgeryToken]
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

    // GET: api/activites/5/calendrier.ics (ou api/activities/5/calendar.ics)
    // Export universel au standard RFC 5545 (iCalendar) pour Outlook, Apple Calendar et Google Calendar
    [HttpGet("{id:int}/calendrier.ics")]
    [HttpGet("{id:int}/calendar.ics")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExporterCalendrierIcs(int id)
    {
        var activite = await _context.Activites
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (activite == null)
        {
            return NotFound(new { message = $"Activité #{id} introuvable." });
        }

        var debut = activite.DateHeure.ToUniversalTime();
        var fin = activite.DateFin > activite.DateHeure 
            ? activite.DateFin.ToUniversalTime() 
            : debut.AddHours(2);

        var uid = $"activite-{activite.Id}@v3r.ca";
        var dateStamp = DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ");
        var dateDebutStr = debut.ToString("yyyyMMddTHHmmssZ");
        var dateFinStr = fin.ToString("yyyyMMddTHHmmssZ");

        // Échappement standard des textes selon RFC 5545
        static string NettoyerTexteIcs(string? texte)
        {
            if (string.IsNullOrEmpty(texte)) return string.Empty;
            return texte
                .Replace("\\", "\\\\")
                .Replace(";", "\\;")
                .Replace(",", "\\,")
                .Replace("\r\n", "\\n")
                .Replace("\n", "\\n")
                .Replace("\r", "\\n");
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine("BEGIN:VCALENDAR");
        sb.AppendLine("VERSION:2.0");
        sb.AppendLine("PRODID:-//Ville de Trois-Rivieres//Engagement Citoyen//FR");
        sb.AppendLine("CALSCALE:GREGORIAN");
        sb.AppendLine("METHOD:PUBLISH");
        sb.AppendLine("BEGIN:VEVENT");
        sb.AppendLine($"UID:{uid}");
        sb.AppendLine($"DTSTAMP:{dateStamp}");
        sb.AppendLine($"DTSTART:{dateDebutStr}");
        sb.AppendLine($"DTEND:{dateFinStr}");
        sb.AppendLine($"SUMMARY:{NettoyerTexteIcs(activite.Titre)}");
        sb.AppendLine($"DESCRIPTION:{NettoyerTexteIcs(activite.Description)}");
        var lieuComplet = !string.IsNullOrEmpty(activite.Lieu) && activite.Lieu.Contains("Trois-Rivières", StringComparison.OrdinalIgnoreCase)
            ? activite.Lieu
            : $"{activite.Lieu}, Trois-Rivières, QC";
        sb.AppendLine($"LOCATION:{NettoyerTexteIcs(lieuComplet)}");
        sb.AppendLine("ORGANIZER;CN=Ville de Trois-Rivières:mailto:citoyen@v3r.ca");
        sb.AppendLine("STATUS:CONFIRMED");
        sb.AppendLine("END:VEVENT");
        sb.AppendLine("END:VCALENDAR");

        var octets = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
        var nomFichier = $"activite-{activite.Id}.ics";

        return File(octets, "text/calendar; charset=utf-8", nomFichier);
    }
}
