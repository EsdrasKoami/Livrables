namespace EngagementCitoyen.Web.Models;

public class ActiviteAffichage
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime DateFin { get; set; } // Plage horaire
    public string Adresse { get; set; } = string.Empty;
    public int CapaciteMax { get; set; }
    public int InscriptionsCount { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public string? MaterielRequis { get; set; }

    public double Latitude { get; set; } = 46.3432;
    public double Longitude { get; set; } = -72.5429;
    public double DistanceKm { get; set; }

    public string DistanceTexte
    {
        get
        {
            if (DistanceKm < 0.1) return "À moins de 100 m";
            if (DistanceKm < 1.0) return $"À {Math.Round(DistanceKm * 1000)} m";
            return $"À {DistanceKm:F1} km";
        }
    }

    public int PlacesRestantes => Math.Max(0, CapaciteMax - InscriptionsCount);
    public bool EstComplete => PlacesRestantes == 0;

    public string PlageHoraireTexte
    {
        get
        {
            var culture = new System.Globalization.CultureInfo("fr-CA");
            string dateJour = Date.ToString("dddd d MMMM yyyy", culture);
            string heureDebut = Date.ToString("HH'h'mm");
            string heureFin = DateFin != default ? DateFin.ToString("HH'h'mm") : "";

            return string.IsNullOrEmpty(heureFin)
                ? $"{dateJour} à {heureDebut}"
                : $"{dateJour} de {heureDebut} à {heureFin}";
        }
    }
}