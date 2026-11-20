using System.Collections.Generic;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// Entité Organisation / Locataire (Tenant SaaS).
/// Permet à la plateforme de desservir plusieurs villes, cégeps, festivals et OBNL
/// de façon isolée et personnalisée (Architecture Multi-tenant).
/// </summary>
public class Organisation
{
    public int Id { get; set; }

    /// <summary>
    /// Nom officiel de l'organisation (ex: "Ville de Trois-Rivières", "Cégep de Trois-Rivières", "FestiVoix").
    /// </summary>
    public string Nom { get; set; } = string.Empty;

    /// <summary>
    /// Identifiant unique d'URL ou sous-domaine (ex: "v3r", "cegep-tr", "festivoix", "plein-air").
    /// </summary>
    public string CodeSlug { get; set; } = string.Empty;

    /// <summary>
    /// Description de l'organisation ou de sa mission.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// URL du logo de l'organisation.
    /// </summary>
    public string LogoUrl { get; set; } = string.Empty;

    /// <summary>
    /// Code couleur hexadécimal de la marque (ex: "#1A365D" pour le bleu marine trifluvien).
    /// </summary>
    public string CouleurPrimaire { get; set; } = "#1A365D";

    /// <summary>
    /// Niveau de souscription SaaS ("Gratuit", "MunicipalitePro", "Enterprise").
    /// </summary>
    public string PlanAbonnement { get; set; } = "MunicipalitePro";

    /// <summary>
    /// Indique si l'organisation est active sur la plateforme.
    /// </summary>
    public bool EstActif { get; set; } = true;

    /// <summary>
    /// Courriel de contact administratif de l'organisation.
    /// </summary>
    public string CourrielContact { get; set; } = string.Empty;

    /// <summary>
    /// Collection des activités rattachées à ce locataire.
    /// </summary>
    public ICollection<Activite> Activites { get; set; } = new List<Activite>();
}
