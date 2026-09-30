namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Maintient l'état de navigation et d'affichage pour la session active du citoyen
/// </summary>
public class SessionStateService
{
    /// <summary>
    /// Indique si l'affiche promotionnelle a déjà été affichée ou fermée au démarrage de la page
    /// </summary>
    public bool PromoAfficheeOuFermee { get; set; } = false;

    /// <summary>
    /// Langue courante sélectionnée par le citoyen ("FR" ou "EN")
    /// </summary>
    public string Langue { get; set; } = "FR";

    public bool EstAnglais => Langue == "EN";

    /// <summary>
    /// Indique si le citoyen a accepté de partager sa localisation géographique
    /// </summary>
    public bool LocalisationPartagee { get; set; } = false;

    /// <summary>
    /// Indique si la popup de demande de localisation a déjà été traitée
    /// </summary>
    public bool DemandeLocalisationTraitee { get; set; } = false;

    public double UserLatitude { get; set; } = 46.3432;
    public double UserLongitude { get; set; } = -72.5429;

    /// <summary>
    /// Indique si le mode sombre est activé
    /// </summary>
    public bool ModeSombre { get; set; } = false;

    public void BasculerLangue()
    {
        Langue = Langue == "FR" ? "EN" : "FR";
    }

    public void BasculerModeSombre()
    {
        ModeSombre = !ModeSombre;
    }
}
