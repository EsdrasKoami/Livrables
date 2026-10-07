using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.DTOs;

public class CreerSuggestionDto
{
    [Required(ErrorMessage = "Le titre de la suggestion est obligatoire.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Le titre doit contenir entre 5 et 150 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "La description doit contenir entre 10 et 1000 caractères.")]
    public string Description { get; set; } = string.Empty;

    [StringLength(50)]
    public string? Categorie { get; set; }

    [StringLength(100)]
    public string? Quartier { get; set; }
}

public class CreateSuggestionDto : CreerSuggestionDto
{
}
