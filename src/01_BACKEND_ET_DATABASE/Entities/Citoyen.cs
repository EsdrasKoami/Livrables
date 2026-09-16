namespace EngagementCitoyen.Backend.Entities;

public class Citoyen
{
    public int Id { get; set; }
    public string NomComplet { get; set; } = string.Empty;
    public string Courriel { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
