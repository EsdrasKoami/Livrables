namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// DTO de réponse lors de l'inscription en liste d'attente (Waitlist FIFO)
/// </summary>
public class ReponseListeAttenteDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public int CitoyenId { get; set; }
    public string CitoyenNom { get; set; } = string.Empty;
    public string CitoyenCourriel { get; set; } = string.Empty;
    public int PositionListeAttente { get; set; }
    public DateTime DateInscription { get; set; }
    public string Statut { get; set; } = "ListeAttente";
    public string Message { get; set; } = string.Empty;
}

public class WaitlistResponseDto : ReponseListeAttenteDto
{
}
