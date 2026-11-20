namespace EngagementCitoyen.Backend.DTOs
{
    /// <summary>
    /// DTO officiel pour la fiche de détails d'une activité municipale
    /// Conforme au devis de la Ville de Trois-Rivières et aux Règles d'Affaires
    /// </summary>
    public class ActiviteDetailDto
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DateHeure { get; set; }
        public string Lieu { get; set; } = string.Empty;
        public int CapaciteMax { get; set; }
        public int PlacesRestantes { get; set; }
        public string Statut { get; set; } = string.Empty;
        public string? ImageRef { get; set; }

        public double Latitude { get; set; } = 46.3432;
        public double Longitude { get; set; } = -72.5429;

        public string? MaterielRequis { get; set; }

        // Attributs SaaS Multi-tenant
        public int? OrganisationId { get; set; }
        public string OrganisationNom { get; set; } = "Ville de Trois-Rivières";

        // Fermeture automatique 24 heures avant le début
        public bool InscriptionsFermees { get; set; }

        // Inscriptions non encore ouvertes (+ de 60 jours ou édition future)
        public bool InscriptionsNonOuvertes => DateHeure > DateTime.UtcNow.AddDays(60);
    }
}

namespace EngagementCitoyen.Shared.DTOs
{
    public class ActiviteDetailDto : EngagementCitoyen.Backend.DTOs.ActiviteDetailDto
    {
    }
}
