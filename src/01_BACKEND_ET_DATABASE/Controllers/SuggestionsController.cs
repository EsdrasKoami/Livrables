using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Backend.Entities;

namespace EngagementCitoyen.Backend.Controllers;

/// <summary>
/// Contrôleur API REST : Suggestions (Boîte à Idées Citoyennes & Démocratie Participative)
/// Permet aux citoyens de soumettre des idées d'activités/ateliers et de voter.
/// </summary>
[ApiController]
[Route("api/suggestions")]
public class SuggestionsController : ControllerBase
{
    private readonly AppDbContext _context;

    public SuggestionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/suggestions
    // Récupère toutes les suggestions citoyennes approuvées, triées par nombre de votes (plus populaire d'abord)
    [HttpGet]
    [ProducesResponseType(typeof(List<SuggestionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? categorie = null,
        [FromQuery] string? quartier = null,
        [FromQuery] string? recherche = null)
    {
        var query = _context.SuggestionsCitoyennes
            .AsNoTracking()
            .Where(s => s.EstApprouvee);

        if (!string.IsNullOrWhiteSpace(categorie))
        {
            var catNettoye = categorie.Trim().ToLower();
            query = query.Where(s => s.Categorie.ToLower().Contains(catNettoye));
        }

        if (!string.IsNullOrWhiteSpace(quartier))
        {
            var quartierNettoye = quartier.Trim().ToLower();
            query = query.Where(s => s.Quartier.ToLower().Contains(quartierNettoye));
        }

        if (!string.IsNullOrWhiteSpace(recherche))
        {
            var rech = recherche.Trim().ToLower();
            query = query.Where(s => s.Titre.ToLower().Contains(rech) || s.Description.ToLower().Contains(rech));
        }

        var suggestions = await query
            .OrderByDescending(s => s.NombreVotes)
            .ThenByDescending(s => s.DateCreation)
            .Select(s => new SuggestionDto
            {
                Id = s.Id,
                Titre = s.Titre,
                Description = s.Description,
                Categorie = s.Categorie,
                Quartier = s.Quartier,
                NombreVotes = s.NombreVotes,
                DateCreation = s.DateCreation,
                EstApprouvee = s.EstApprouvee
            })
            .ToListAsync();

        return Ok(suggestions);
    }

    // GET: api/suggestions/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuggestionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var suggestion = await _context.SuggestionsCitoyennes
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id && s.EstApprouvee);

        if (suggestion == null)
        {
            return NotFound(new { message = $"Suggestion #{id} introuvable." });
        }

        var dto = new SuggestionDto
        {
            Id = suggestion.Id,
            Titre = suggestion.Titre,
            Description = suggestion.Description,
            Categorie = suggestion.Categorie,
            Quartier = suggestion.Quartier,
            NombreVotes = suggestion.NombreVotes,
            DateCreation = suggestion.DateCreation,
            EstApprouvee = suggestion.EstApprouvee
        };

        return Ok(dto);
    }

    // POST: api/suggestions
    // Soumission d'une nouvelle idée d'activité citoyenne
    [HttpPost]
    [ProducesResponseType(typeof(SuggestionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreerSuggestionDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Nettoyage anti-XSS stricte
        var titreSansHtml = NettoyerHtml(request.Titre);
        var descSansHtml = NettoyerHtml(request.Description);

        if (string.IsNullOrWhiteSpace(titreSansHtml) || titreSansHtml.Length < 5)
        {
            return BadRequest(new { message = "Le titre ne contient pas de texte valide." });
        }

        if (string.IsNullOrWhiteSpace(descSansHtml) || descSansHtml.Length < 10)
        {
            return BadRequest(new { message = "La description ne contient pas de texte valide." });
        }

        var suggestion = new SuggestionCitoyenne
        {
            Titre = titreSansHtml,
            Description = descSansHtml,
            Categorie = !string.IsNullOrWhiteSpace(request.Categorie) ? NettoyerHtml(request.Categorie) : "Général",
            Quartier = !string.IsNullOrWhiteSpace(request.Quartier) ? NettoyerHtml(request.Quartier) : "Trois-Rivières",
            NombreVotes = 1, // Vote initial automatique de l'auteur
            DateCreation = DateTime.UtcNow,
            EstApprouvee = true
        };

        _context.SuggestionsCitoyennes.Add(suggestion);

        // Journal d'audit Loi 25
        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Création de suggestion",
            EntiteConcernee = "SuggestionCitoyenne",
            EntiteId = suggestion.Id,
            Details = $"Soumission d'une nouvelle idée d'activité : '{suggestion.Titre}' ({suggestion.Categorie})",
            DateAction = DateTime.UtcNow,
            Auteur = "Citoyen"
        });

        await _context.SaveChangesAsync();

        var dto = new SuggestionDto
        {
            Id = suggestion.Id,
            Titre = suggestion.Titre,
            Description = suggestion.Description,
            Categorie = suggestion.Categorie,
            Quartier = suggestion.Quartier,
            NombreVotes = suggestion.NombreVotes,
            DateCreation = suggestion.DateCreation,
            EstApprouvee = suggestion.EstApprouvee
        };

        return CreatedAtAction(nameof(GetById), new { id = suggestion.Id }, dto);
    }

    // POST: api/suggestions/5/voter (ou api/suggestions/5/vote)
    // Incrémente le compteur de votes d'une suggestion (+1)
    [HttpPost("{id:int}/voter")]
    [HttpPost("{id:int}/vote")]
    [ProducesResponseType(typeof(SuggestionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Vote(int id)
    {
        var suggestion = await _context.SuggestionsCitoyennes.FindAsync(id);
        if (suggestion == null || !suggestion.EstApprouvee)
        {
            return NotFound(new { message = $"Suggestion #{id} introuvable." });
        }

        suggestion.NombreVotes += 1;

        _context.LogsAudit.Add(new LogAudit
        {
            Action = "Vote Citoyen",
            EntiteConcernee = "SuggestionCitoyenne",
            EntiteId = suggestion.Id,
            Details = $"Vote ajouté pour l'idée '{suggestion.Titre}' (Total: {suggestion.NombreVotes})",
            DateAction = DateTime.UtcNow,
            Auteur = "Citoyen"
        });

        await _context.SaveChangesAsync();

        var dto = new SuggestionDto
        {
            Id = suggestion.Id,
            Titre = suggestion.Titre,
            Description = suggestion.Description,
            Categorie = suggestion.Categorie,
            Quartier = suggestion.Quartier,
            NombreVotes = suggestion.NombreVotes,
            DateCreation = suggestion.DateCreation,
            EstApprouvee = suggestion.EstApprouvee
        };

        return Ok(dto);
    }

    private static string NettoyerHtml(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var sansScripts = Regex.Replace(input, @"<script[^>]*?>.*?</script>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
        var sansStyles = Regex.Replace(sansScripts, @"<style[^>]*?>.*?</style>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
        var sansBalises = Regex.Replace(sansStyles, @"<.*?>", string.Empty);
        return System.Net.WebUtility.HtmlDecode(sansBalises).Trim();
    }
}
