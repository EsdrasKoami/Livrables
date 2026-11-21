using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Web.Models;

/// <summary>
/// Modèle de formulaire pour la création et la modification d'activités dans le tableau de bord administrateur
/// </summary>
public class ActiviteEditionModel : IValidatableObject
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

    
    [MaxLength(255, ErrorMessage = "Le lieu ne doit pas dépasser 255 caractères.")]
    public string Lieu { get; set; } = "Trois-Rivières";

    public bool SansAdresse { get; set; } = false;

    [Required]
    [Range(1, 10000, ErrorMessage = "La capacité doit être d'au moins 1 place.")]
    public int CapaciteMax { get; set; } = 30;

    public string Tags { get; set; } = "Communauté, Loisir";

    public string? MaterielRequis { get; set; }

    /// <summary>
    /// Type de récurrence de l'activité (Ajout fonctionnel No 11) : Ponctuelle, Hebdomadaire, Bimensuelle, Multisessions
    /// </summary>
    public string TypeRecurrence { get; set; } = "Ponctuelle";

    /// <summary>
    /// Nombre de séances programmées (Ajout fonctionnel No 11)
    /// </summary>
    [Range(1, 24, ErrorMessage = "Le nombre de séances doit être compris entre 1 et 24.")]
    public int NombreSeances { get; set; } = 1;

    /// <summary>
    /// Salle ou ressource municipale assignée pour la détection des conflits (Ajout fonctionnel No 13)
    /// </summary>
    public string SalleOuRessource { get; set; } = "Salle polyvalente principale";

    public string? ImageRef { get; set; } = "/images/activites/culture-default.jpg";

    public double Latitude { get; set; } = 0;
    public double Longitude { get; set; } = 0;

    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!SansAdresse && string.IsNullOrWhiteSpace(Lieu))
        {
            yield return new ValidationResult(
                "Le lieu est obligatoire.",
                new[] { nameof(Lieu) }
            );
        }
    }

}

