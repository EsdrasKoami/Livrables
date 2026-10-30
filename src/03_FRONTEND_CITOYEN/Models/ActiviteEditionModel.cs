using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Web.Models;

/// <summary>
/// Modèle de formulaire pour la création et la modification d'activités dans le tableau de bord administrateur
/// </summary>
public class ActiviteEditionModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le titre de l'activité est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le titre ne doit pas dépasser 100 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "La date et l'heure de début sont obligatoires.")]
    public DateTime DateDebut { get; set; } = DateTime.Now.Date.AddDays(7).AddHours(14);

    [Required(ErrorMessage = "La date et l'heure de fin sont obligatoires.")]
    public DateTime DateFin { get; set; } = DateTime.Now.Date.AddDays(7).AddHours(16);

    [Required(ErrorMessage = "Le lieu est obligatoire.")]
    [MaxLength(255, ErrorMessage = "Le lieu ne doit pas dépasser 255 caractères.")]
    public string Lieu { get; set; } = "Trois-Rivières";

    [Required]
    [Range(1, 10000, ErrorMessage = "La capacité doit être d'au moins 1 place.")]
    public int CapaciteMax { get; set; } = 30;

    public string Tags { get; set; } = "Communauté, Loisir";

    public string? MaterielRequis { get; set; }

    public string? ImageRef { get; set; } = "/images/activites/culture-default.jpg";

    public double Latitude { get; set; } = 46.3432;
    public double Longitude { get; set; } = -72.5429;
}

