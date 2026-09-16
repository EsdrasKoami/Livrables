namespace EngagementCitoyen.Backend.DTOs;

public class ActivityDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Adresse { get; set; } = string.Empty;
    public int CapaciteMax { get; set; }
    public int InscriptionsCount { get; set; }
    public int PlacesRestantes => CapaciteMax - InscriptionsCount;
    public bool EstComplete => PlacesRestantes <= 0;
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public string PlageHoraireTexte => $"{DateDebut:dddd d MMMM yyyy 'de' HH'h'mm} à {DateFin:HH'h'mm}";
}
