using System.ComponentModel.DataAnnotations;
using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// 1. Entité : Activité
/// Stocke les informations relatives aux événements ou corvées proposés par la Ville.
/// </summary>
public class Activite
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de l'activité est obligatoire.")]
    [MaxLength(100, ErrorMessage = "Le titre ne peut pas dépasser 100 caractères.")]
    public string Titre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; set; } = string.Empty;

    // Date et heure de début de l'activité (exigence : DateHeure)
    [Required]
    public DateTime DateHeure { get; set; }

    // Alias pour la compatibilité avec le frontend existant
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public DateTime DateDebut
    {
        get => DateHeure;
        set => DateHeure = value;
    }

    public DateTime DateFin { get; set; }

    // Adresse ou nom du parc/lieu (exigence : Lieu - String(255))
    [MaxLength(255, ErrorMessage = "Le lieu ne peut pas dépasser 255 caractères.")]
    public string Lieu { get; set; } = string.Empty;

    // Alias pour la compatibilité avec le frontend existant
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string Adresse
    {
        get => Lieu;
        set => Lieu = value;
    }

    // Nombre total de places offertes (exigence : CapaciteMax)
    [Required]
    [Range(1, 10000, ErrorMessage = "La capacité doit être d'au moins 1 place.")]
    public int CapaciteMax { get; set; }

    // Statut : Ouverte, Complète, Annulée, Passée (exigence : Enum)
    public StatutActivite Statut { get; set; } = StatutActivite.Ouverte;

    // Référence vers un visuel illustratif (exigence : ImageRef - String(URL))
    public string? ImageRef { get; set; }

    // Alias pour la compatibilité avec le frontend existant
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string ImageUrl
    {
        get => ImageRef ?? string.Empty;
        set => ImageRef = value;
    }

    public string Tags { get; set; } = string.Empty;

    // Coordonnées GPS pour le calcul de proximité et filtre par rayon (Trois-Rivières / Mauricie)
    public double Latitude { get; set; } = 46.3432;
    public double Longitude { get; set; } = -72.5429;

    // Matériel ou éléments requis pour participer (ex: pelle, bottes, etc.)
    public string? MaterielRequis { get; set; }

    /// <summary>
    /// Identifiant de l'organisation / locataire SaaS (par défaut 1 = Ville de Trois-Rivières).
    /// Nullable pour garantir la tolérance aux contextes de test isolés.
    /// </summary>
    public int? OrganisationId { get; set; }
    public Organisation? Organisation { get; set; }

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}