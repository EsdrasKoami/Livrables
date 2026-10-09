using Microsoft.JSInterop;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Maintient l'état de navigation et d'affichage pour la session active du citoyen avec persistance locale
/// </summary>
public class SessionStateService
{
    private bool _initialise = false;

    /// <summary>
    /// Événement déclenché lors d'un changement d'état
    /// </summary>
    public event Action? OnChange;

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

    public async Task InitialiserAsync(IJSRuntime js)
    {
        if (_initialise) return;
        _initialise = true;

        try
        {
            var savedLang = await js.InvokeAsync<string?>("sessionStateStorage.get", "v3r_langue");
            if (!string.IsNullOrEmpty(savedLang))
            {
                Langue = savedLang.ToUpperInvariant() == "EN" ? "EN" : "FR";
            }

            var savedTheme = await js.InvokeAsync<string?>("sessionStateStorage.get", "v3r_mode_sombre");
            if (!string.IsNullOrEmpty(savedTheme))
            {
                ModeSombre = savedTheme.ToLowerInvariant() == "true";
            }

            OnChange?.Invoke();
        }
        catch
        {
            // Tolérance si JSInterop n'est pas encore prêt
        }
    }

    public async Task BasculerLangueAsync(IJSRuntime? js = null)
    {
        Langue = Langue == "FR" ? "EN" : "FR";
        OnChange?.Invoke();

        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_langue", Langue);
            }
            catch { }
        }
    }

    public void BasculerLangue()
    {
        Langue = Langue == "FR" ? "EN" : "FR";
        OnChange?.Invoke();
    }

    public async Task BasculerModeSombreAsync(IJSRuntime? js = null)
    {
        ModeSombre = !ModeSombre;
        OnChange?.Invoke();

        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_mode_sombre", ModeSombre ? "true" : "false");
            }
            catch { }
        }
    }

    public void BasculerModeSombre()
    {
        ModeSombre = !ModeSombre;
        OnChange?.Invoke();
    }
}
