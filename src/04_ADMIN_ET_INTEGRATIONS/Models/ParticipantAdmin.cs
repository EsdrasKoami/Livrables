namespace EngagementCitoyen.Web.Admin.Models;

public class ParticipantAdmin
{
    public int InscriptionId { get; set; }
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string NomComplet => $"{Prenom} {Nom}".Trim();
    public string Courriel { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public int NombrePlaces { get; set; } = 1;
    public string? BesoinsParticuliers { get; set; }
    public string StatutPresence { get; set; } = "Inscrit";
}
