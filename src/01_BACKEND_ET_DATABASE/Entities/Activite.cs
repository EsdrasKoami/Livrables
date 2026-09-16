namespace EngagementCitoyen.Backend.Entities;

public class Activite
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public string Adresse { get; set; } = string.Empty;
    public int CapaciteMax { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty; // Stocké sous forme sérialisée (ex: "Culture,Sport")

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}