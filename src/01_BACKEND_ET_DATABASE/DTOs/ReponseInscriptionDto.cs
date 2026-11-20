namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// Réponse après confirmation ou inscription
/// </summary>
public class ReponseInscriptionDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public int? CitoyenId { get; set; }
    public string CitoyenNom { get; set; } = string.Empty;
    public string CitoyenCourriel { get; set; } = string.Empty;
    public string JetonReservation { get; set; } = string.Empty;
    public string ReservationToken
    {
        get => JetonReservation;
        set => JetonReservation = value;
    }
    public string JetonAnnulation { get; set; } = string.Empty;
    public string CancellationCode
    {
        get => JetonAnnulation;
        set => JetonAnnulation = value;
    }
    public DateTime DateInscription { get; set; }
    public DateTime DateExpiration { get; set; }
    public string Statut { get; set; } = string.Empty;
    public int NombrePlaces { get; set; } = 1;
    public string? BesoinsParticuliers { get; set; }
    public string StatutPresence { get; set; } = "Inscrit";
    public string Message { get; set; } = string.Empty;
}

public class RegistrationResponseDto : ReponseInscriptionDto
{
}

public class InscriptionReponseDto : ReponseInscriptionDto
{
}
