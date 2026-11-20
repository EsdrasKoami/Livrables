namespace EngagementCitoyen.Web.Models;

public class ActiviteAffichage
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime DateFin { get; set; } // Plage horaire
    public string Adresse { get; set; } = string.Empty;
    public string Lieu => Adresse;
    public int CapaciteMax { get; set; }
    public int InscriptionsCount { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public string? MaterielRequis { get; set; }

    public double Latitude { get; set; } = 46.3432;
    public double Longitude { get; set; } = -72.5429;
    public double DistanceKm { get; set; }

    // Attributs SaaS Multi-tenant
    public int? OrganisationId { get; set; }
    public string OrganisationNom { get; set; } = "Ville de Trois-Rivières";

    public bool EstAnnulee { get; set; }

    public string ObtenirTitre(bool estAnglais) => TraductionActiviteHelper.TraduireTitre(Titre, estAnglais);
    public string ObtenirTitreCourt(bool estAnglais) => TraductionActiviteHelper.TraduireTitreCourt(Titre, estAnglais);
    public string ObtenirDescription(bool estAnglais) => TraductionActiviteHelper.TraduireDescription(Description, estAnglais);
    public List<string> ObtenirTags(bool estAnglais) => TraductionActiviteHelper.TraduireTags(Tags, estAnglais);
    public string? ObtenirMaterielRequis(bool estAnglais) => TraductionActiviteHelper.TraduireMateriel(MaterielRequis, estAnglais);
    public string ObtenirPlageHoraire(bool estAnglais) => TraductionActiviteHelper.FormaterPlageHoraire(Date, DateFin, estAnglais);
    public string ObtenirDistanceTexte(bool estAnglais) => TraductionActiviteHelper.FormaterDistance(DistanceKm, estAnglais);

    public string DistanceTexte => ObtenirDistanceTexte(false);

    public int PlacesRestantes => Math.Max(0, CapaciteMax - InscriptionsCount);
    public bool EstComplete => PlacesRestantes == 0;
    public bool EstPassee => (DateFin != default ? DateFin : Date) < DateTime.UtcNow;
    public bool InscriptionsNonOuvertes => Date > DateTime.UtcNow.AddDays(60);

    public string PlageHoraireTexte => ObtenirPlageHoraire(false);
}
