namespace EngagementCitoyen.Backend.DTOs;

public class OrganisationDto
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string CodeSlug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string CouleurPrimaire { get; set; } = "#1A365D";
    public string PlanAbonnement { get; set; } = "MunicipalitePro";
    public string CourrielContact { get; set; } = string.Empty;
    public int NombreActivites { get; set; }
}
