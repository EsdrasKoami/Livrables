using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;

namespace EngagementCitoyen.Backend.Controllers;

/// <summary>
/// Contrôleur REST SaaS Multi-organisations / Multi-tenant.
/// Permet de découvrir les organisations clientes de la plateforme (Villes, Cégeps, Festivals, OBNL)
/// et d'obtenir leurs paramètres et identité visuelle.
/// </summary>
[ApiController]
[Route("api/organisations")]
public class OrganisationsController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrganisationsController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Liste toutes les organisations partenaires et clientes actives de la plateforme SaaS.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrganisationDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var orgs = await _context.Organisations
            .AsNoTracking()
            .Where(o => o.EstActif)
            .OrderBy(o => o.Id)
            .Select(o => new OrganisationDto
            {
                Id = o.Id,
                Nom = o.Nom,
                CodeSlug = o.CodeSlug,
                Description = o.Description,
                LogoUrl = o.LogoUrl,
                CouleurPrimaire = o.CouleurPrimaire,
                PlanAbonnement = o.PlanAbonnement,
                CourrielContact = o.CourrielContact,
                NombreActivites = o.Activites.Count(a => a.DateFin >= DateTime.UtcNow)
            })
            .ToListAsync();

        return Ok(orgs);
    }

    /// <summary>
    /// Récupère les détails et la marque d'une organisation par son ID ou son identifiant court (slug).
    /// </summary>
    [HttpGet("{idOuSlug}")]
    [ProducesResponseType(typeof(OrganisationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdOuSlug(string idOuSlug)
    {
        var query = _context.Organisations.AsNoTracking();

        Organisation? org = null;
        if (int.TryParse(idOuSlug, out int id))
        {
            org = await query.FirstOrDefaultAsync(o => o.Id == id && o.EstActif);
        }
        else
        {
            var slug = idOuSlug.Trim().ToLower();
            org = await query.FirstOrDefaultAsync(o => o.CodeSlug.ToLower() == slug && o.EstActif);
        }

        if (org == null)
        {
            return NotFound(new { message = $"Organisation '{idOuSlug}' introuvable." });
        }

        var count = await _context.Activites.CountAsync(a => a.OrganisationId == org.Id && a.DateFin >= DateTime.UtcNow);

        return Ok(new OrganisationDto
        {
            Id = org.Id,
            Nom = org.Nom,
            CodeSlug = org.CodeSlug,
            Description = org.Description,
            LogoUrl = org.LogoUrl,
            CouleurPrimaire = org.CouleurPrimaire,
            PlanAbonnement = org.PlanAbonnement,
            CourrielContact = org.CourrielContact,
            NombreActivites = count
        });
    }
}
