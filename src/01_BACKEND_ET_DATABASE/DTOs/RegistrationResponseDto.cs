namespace EngagementCitoyen.Backend.DTOs;

public class RegistrationResponseDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public int? CitoyenId { get; set; }
    public string CitoyenNom { get; set; } = string.Empty;
    public string CitoyenCourriel { get; set; } = string.Empty;
    public string ReservationToken { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public DateTime DateExpiration { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
