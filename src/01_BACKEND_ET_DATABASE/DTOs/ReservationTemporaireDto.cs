namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// Réponse du gel temporaire de place (20 minutes) pour validation courriel
/// </summary>
public class ReservationTemporaireDto
{
    public string JetonReservation { get; set; } = string.Empty;
    public string ReservationToken
    {
        get => JetonReservation;
        set => JetonReservation = value;
    }

    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public DateTime DateExpiration { get; set; }
    public int MinutesRestantes { get; set; } = 20;
    public string Message { get; set; } = string.Empty;
}

public class HoldResponseDto : ReservationTemporaireDto
{
}
