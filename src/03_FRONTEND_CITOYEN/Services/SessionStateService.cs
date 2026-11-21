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

    /// <summary>
    /// Indique si le mode contraste élevé (accessibilité malvoyants WCAG AAA) est activé
    /// </summary>
    public bool ContrasteEleve { get; set; } = false;

    /// <summary>
    /// Facteur de taille de texte pour malvoyants : "normal", "grand", "tres-grand"
    /// </summary>
    public string TaillePolice { get; set; } = "normal";

    /// <summary>
    /// Choix de consentement aux témoins (Loi 25) : null (non répondu), "tous", "necessaires"
    /// </summary>
    public string? ConsentementCookies { get; set; } = null;

    /// <summary>
    /// Indique si le panneau de gestion des témoins doit être affiché
    /// </summary>
    public bool AfficherGestionnaireCookies { get; set; } = false;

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

            var savedContrast = await js.InvokeAsync<string?>("sessionStateStorage.get", "v3r_contraste_eleve");
            if (!string.IsNullOrEmpty(savedContrast))
            {
                ContrasteEleve = savedContrast.ToLowerInvariant() == "true";
            }

            // Démarrage systématique en taille normale par défaut
            TaillePolice = "normal";
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_taille_police", "normal");
            }
            catch { }

            var savedCookies = await js.InvokeAsync<string?>("sessionStateStorage.get", "v3r_cookies_consent");
            if (!string.IsNullOrEmpty(savedCookies))
            {
                ConsentementCookies = savedCookies;
                try
                {
                    await js.InvokeVoidAsync("eval", "document.documentElement.classList.add('v3r-cookies-accepted')");
                }
                catch { }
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

    public async Task BasculerContrasteEleveAsync(IJSRuntime? js = null)
    {
        ContrasteEleve = !ContrasteEleve;
        OnChange?.Invoke();

        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_contraste_eleve", ContrasteEleve ? "true" : "false");
            }
            catch { }
        }
    }

    public void BasculerContrasteEleve()
    {
        ContrasteEleve = !ContrasteEleve;
        OnChange?.Invoke();
    }

    public bool EstTailleMinimale => TaillePolice == "normal";
    public bool EstTailleMaximale => TaillePolice == "extra-grand";

    public string ObtenirPourcentageTaille() => TaillePolice switch
    {
        "grand" => "130%",
        "tres-grand" => "160%",
        "extra-grand" => "195%",
        _ => "100%"
    };

    public string ObtenirNomTaille(bool estAnglais = false) => (TaillePolice, estAnglais) switch
    {
        ("grand", true) => "Large",
        ("grand", false) => "Grand",
        ("tres-grand", true) => "Very Large",
        ("tres-grand", false) => "Très grand",
        ("extra-grand", true) => "Maximum",
        ("extra-grand", false) => "Maximum",
        (_, true) => "Normal",
        (_, false) => "Normal"
    };

    public string ObtenirIndicateurTaille() => TaillePolice switch
    {
        "grand" => "A+",
        "tres-grand" => "A++",
        "extra-grand" => "A+++",
        _ => "A"
    };

    public string ObtenirIndicateurTailleCourt() => TaillePolice switch
    {
        "grand" => "+",
        "tres-grand" => "++",
        "extra-grand" => "+++",
        _ => ""
    };

    public async Task AugmenterTaillePoliceAsync(IJSRuntime? js = null)
    {
        var nouvelle = TaillePolice switch
        {
            "normal" => "grand",
            "grand" => "tres-grand",
            "tres-grand" => "extra-grand",
            "extra-grand" => "extra-grand",
            _ => "grand"
        };
        await ChangerTaillePoliceAsync(nouvelle, js);
    }

    public async Task DiminuerTaillePoliceAsync(IJSRuntime? js = null)
    {
        var nouvelle = TaillePolice switch
        {
            "extra-grand" => "tres-grand",
            "tres-grand" => "grand",
            "grand" => "normal",
            "normal" => "normal",
            _ => "normal"
        };
        await ChangerTaillePoliceAsync(nouvelle, js);
    }

    public async Task ReinitialiserTaillePoliceAsync(IJSRuntime? js = null)
    {
        await ChangerTaillePoliceAsync("normal", js);
    }

    public async Task CyclerTaillePoliceAsync(IJSRuntime? js = null)
    {
        var nouvelle = TaillePolice switch
        {
            "normal" => "grand",
            "grand" => "tres-grand",
            "tres-grand" => "extra-grand",
            _ => "normal"
        };
        await ChangerTaillePoliceAsync(nouvelle, js);
    }

    public async Task ChangerTaillePoliceAsync(string nouvelleTaille, IJSRuntime? js = null)
    {
        TaillePolice = nouvelleTaille;
        OnChange?.Invoke();

        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_taille_police", TaillePolice);
            }
            catch { }
        }
    }

    public async Task EnregistrerConsentementCookiesAsync(string choix, IJSRuntime? js = null)
    {
        ConsentementCookies = choix;
        AfficherGestionnaireCookies = false;
        OnChange?.Invoke();

        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_cookies_consent", choix);
                await js.InvokeVoidAsync("eval", "document.documentElement.classList.add('v3r-cookies-accepted')");
            }
            catch { }
        }
    }

    public void OuvrirGestionnaireCookies()
    {
        AfficherGestionnaireCookies = true;
        OnChange?.Invoke();
    }

    public void FermerGestionnaireCookies()
    {
        AfficherGestionnaireCookies = false;
        OnChange?.Invoke();
    }
}
