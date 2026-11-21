namespace EngagementCitoyen.Web.Admin.Models;

public class BilletValidationResultDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string CitoyenNomComplet { get; set; } = string.Empty;
    public string CitoyenCourriel { get; set; } = string.Empty;
    public string ActiviteTitre { get; set; } = string.Empty;
    public string OrganisationNom { get; set; } = string.Empty;
    public DateTime DateHeure { get; set; }
    public DateTime DateInscription { get; set; }
    public string Lieu { get; set; } = string.Empty;
    public int NombrePlaces { get; set; } = 1;
    public string StatutInscription { get; set; } = string.Empty;
    public string StatutPresence { get; set; } = "Inscrit";
    public string CodePass { get; set; } = string.Empty;
    public bool EstValide { get; set; }
    public string MessageValidation { get; set; } = string.Empty;
}

public class EvaluationRecapDto
{
    public int TotalEvaluations { get; set; }
    public double NoteMoyenne { get; set; }
    public int Etoiles5 { get; set; }
    public int Etoiles4 { get; set; }
    public int Etoiles3 { get; set; }
    public int Etoiles2 { get; set; }
    public int Etoiles1 { get; set; }
    public List<EvaluationItemDto> DerniersAvis { get; set; } = new();
}

public class EvaluationItemDto
{
    public string ActiviteTitre { get; set; } = string.Empty;
    public int Note { get; set; }
    public string Criteres { get; set; } = string.Empty;
    public string Commentaire { get; set; } = string.Empty;
    public DateTime DateAction { get; set; }
}
