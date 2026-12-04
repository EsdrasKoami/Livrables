using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// Représente l'état d'activation dynamique d'une fonctionnalité de la plateforme.
/// </summary>
public class ParametreFonctionnalite
{
    public int Id { get; set; }

    [Required]
    [MaxLength(80)]
    public string Cle { get; set; } = string.Empty;

    [Required]
    [MaxLength(140)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(400)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Categorie { get; set; } = "Portail Citoyen";

    [MaxLength(60)]
    public string IconeCss { get; set; } = "bi-sliders";

    public int OrdreAffichage { get; set; }

    public bool EstActive { get; set; } = true;

    public DateTime DateMiseAJour { get; set; } = DateTime.UtcNow;
}
