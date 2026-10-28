namespace EngagementCitoyen.Web.Admin.Models;

public class ParticipantAdmin
{
    public string Prenom { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Courriel { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
}