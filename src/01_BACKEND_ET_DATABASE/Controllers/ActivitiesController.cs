using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController : ControllerBase
{
    private readonly AppDbContext _context;

    public ActivitiesController(AppDbContext context)
    {
        _context = context;
    }
    // GET: api/activities
    [HttpGet]
    [ProducesResponseType(typeof(List<ActivityDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var maintenant = DateTime.UtcNow;

        var activites = await _context.Activites
            .AsNoTracking()
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Titre = a.Titre,
                Description = a.Description,
                DateDebut = a.DateDebut,
                DateFin = a.DateFin,
                Adresse = a.Adresse,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee ||
                    (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)),
                ImageUrl = a.ImageUrl,
                Tags = a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            })
            .ToListAsync();

        return Ok(activites);
    }

    // GET: api/activities/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ActivityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var maintenant = DateTime.UtcNow;

        var activite = await _context.Activites
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new ActivityDto
            {
                Id = a.Id,
                Titre = a.Titre,
                Description = a.Description,
                DateDebut = a.DateDebut,
                DateFin = a.DateFin,
                Adresse = a.Adresse,
                CapaciteMax = a.CapaciteMax,
                InscriptionsCount = a.Inscriptions.Count(i =>
                    i.Statut == StatutInscription.Confirmee ||
                    (i.Statut == StatutInscription.EnAttente && i.DateExpiration > maintenant)),
                ImageUrl = a.ImageUrl,
                Tags = a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
            })
            .FirstOrDefaultAsync();

        if (activite == null)
            return NotFound(new { message = $"Activité #{id} introuvable." });

        return Ok(activite);
    }
}