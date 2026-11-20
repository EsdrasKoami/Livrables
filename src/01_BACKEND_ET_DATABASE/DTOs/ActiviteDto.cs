using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.DTOs;

public class ActiviteDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public DateTime DateDebut { get; set; }
    public DateTime DateHeure => DateDebut;
    public DateTime DateFin { get; set; }

    public string Adresse { get; set; } = string.Empty;
    public string Lieu => Adresse;

    public int CapaciteMax { get; set; }
    public int InscriptionsCount { get; set; }
    public int PlacesRestantes => Math.Max(0, CapaciteMax - InscriptionsCount);
    public bool EstComplete => PlacesRestantes <= 0;

    // Statut calculé ou officiel : Ouverte, Complete, Annulee, Passee
    public string Statut { get; set; } = "Ouverte";

    public string ImageUrl { get; set; } = string.Empty;
    public string ImageRef => ImageUrl;

    public List<string> Tags { get; set; } = new();
    public string? MaterielRequis { get; set; }
    public string PlageHoraireTexte => $"{DateDebut:dddd d MMMM yyyy 'de' HH'h'mm} à {DateFin:HH'h'mm}";

    // Attributs SaaS Multi-tenant
    public int? OrganisationId { get; set; }
    public string OrganisationNom { get; set; } = "Ville de Trois-Rivières";

    public bool InscriptionsOuvertes => DateDebut > DateTime.UtcNow.AddHours(24) && !EstComplete && Statut != "Annulee" && Statut != "Passee";
}

public class ActivityDto : ActiviteDto
{
}
