namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// Réponse après annulation autonome d'une inscription par un citoyen
/// </summary>
public class AnnulationReponseDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string ActiviteTitre { get; set; } = string.Empty;
    public DateTime DateAnnulation { get; set; }
    public int PlacesRestantesApresAnnulation { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class CancellationResponseDto : AnnulationReponseDto
{
}
