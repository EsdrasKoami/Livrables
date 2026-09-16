using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.Entities;

public class Inscription
{
    public int Id { get; set; }
    public int ActiviteId { get; set; }
    public Activite Activite { get; set; } = null!;

    // Nullable car au moment du clic sur "S'inscrire", on ne connaît pas encore son nom/email
    public int? CitoyenId { get; set; }
    public Citoyen? Citoyen { get; set; }

    public string ReservationToken { get; set; } = Guid.NewGuid().ToString();
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    public DateTime DateExpiration { get; set; } // UtcNow + 10 minutes
    public StatutInscription Statut { get; set; } = StatutInscription.EnAttente;
}
