using System;
using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// Entité : SuggestionCitoyenne (Boîte à Idées & Démocratie Participative)
/// Permet aux citoyens de soumettre des projets d'ateliers et de voter pour leurs préférés.
/// </summary>
public class SuggestionCitoyenne
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre de la suggestion est obligatoire.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Le titre doit contenir entre 5 et 150 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description de la suggestion est obligatoire.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La description doit contenir entre 10 et 1000 caractères.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(50)]
    public string Categorie { get; set; } = "Général";

    [StringLength(100)]
    public string Quartier { get; set; } = "Trois-Rivières";

    public int NombreVotes { get; set; } = 0;

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public bool EstApprouvee { get; set; } = true;
}

public class Suggestion : SuggestionCitoyenne
{
}
