namespace EngagementCitoyen.Backend.DTOs;

public class HoldResponseDto
{
    public string ReservationToken { get; set; } = string.Empty;
    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public DateTime DateExpiration { get; set; }
    public int MinutesRestantes { get; set; } = 10;
    public string Message { get; set; } = string.Empty;
}
