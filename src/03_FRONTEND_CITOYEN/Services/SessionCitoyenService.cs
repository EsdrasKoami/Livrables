using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Maintient l'état d'authentification et les coordonnées de la session active du citoyen.
/// Conforme à la Loi 25 : persistance locale chiffrée/signée et pré-remplissage des formulaires municipaux.
/// </summary>
public class SessionCitoyenService
{
    private const string CleSessionProtegee = "v3r_citoyen_session";
    private const string CleSessionLegacy = "v3r_citoyen_courriel";
    private readonly ITimeLimitedDataProtector? _protector;
    private bool _initialise = false;

    public SessionCitoyenService(IDataProtectionProvider? dataProtectionProvider = null)
    {
        _protector = dataProtectionProvider?
            .CreateProtector("EngagementCitoyen.SessionCitoyen.v1")
            .ToTimeLimitedDataProtector();
    }

    public event Action? OnChange;

    public bool EstConnecte => CitoyenConnecte != null;

    public Citoyen? CitoyenConnecte { get; private set; }

    public string Courriel => CitoyenConnecte?.Courriel ?? string.Empty;

    public string Prenom => CitoyenConnecte?.Prenom ?? string.Empty;

    public string Nom => CitoyenConnecte?.Nom ?? string.Empty;

    public string NomComplet => CitoyenConnecte?.NomComplet ?? string.Empty;

    public string Telephone => CitoyenConnecte?.Telephone ?? string.Empty;

    /// <summary>
    /// Initialise la session citoyenne à partir du stockage local signé du navigateur
    /// </summary>
    public async Task InitialiserAsync(IJSRuntime js, AppDbContext dbContext)
    {
        if (_initialise) return;
        _initialise = true;

        if (_protector == null) return;

        try
        {
            var jetonProtege = await js.InvokeAsync<string?>("sessionStateStorage.get", CleSessionProtegee);
            if (!string.IsNullOrWhiteSpace(jetonProtege) && CitoyenConnecte == null)
            {
                string courrielDecode = _protector.Unprotect(jetonProtege);
                if (!string.IsNullOrWhiteSpace(courrielDecode))
                {
                    var courrielNorm = courrielDecode.Trim().ToLowerInvariant();
                    var citoyen = await dbContext.Citoyens
                        .AsNoTracking()
                        .FirstOrDefaultAsync(c => c.Courriel.ToLower() == courrielNorm);

                    if (citoyen != null)
                    {
                        CitoyenConnecte = citoyen;
                        OnChange?.Invoke();
                    }
                }
            }
        }
        catch
        {
            // Jeton invalide/expiré ou JSInterop indisponible : purge défensive
            try { await js.InvokeVoidAsync("sessionStateStorage.set", CleSessionProtegee, ""); } catch { }
        }
    }

    /// <summary>
    /// Ouvre la session citoyenne et mémorise un jeton chiffré/signé localement
    /// </summary>
    public async Task OuvrirSessionAsync(Citoyen citoyen, IJSRuntime? js = null)
    {
        CitoyenConnecte = citoyen;
        if (js != null && _protector != null && !string.IsNullOrWhiteSpace(citoyen.Courriel))
        {
            try
            {
                string jeton = _protector.Protect(citoyen.Courriel.Trim().ToLowerInvariant(), TimeSpan.FromHours(12));
                await js.InvokeVoidAsync("sessionStateStorage.set", CleSessionProtegee, jeton);
                await js.InvokeVoidAsync("sessionStateStorage.set", CleSessionLegacy, "");
            }
            catch { }
        }
        OnChange?.Invoke();
    }

    /// <summary>
    /// Ferme la session citoyenne et purge le stockage local
    /// </summary>
    public async Task FermerSessionAsync(IJSRuntime? js = null)
    {
        CitoyenConnecte = null;
        if (js != null)
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", CleSessionProtegee, "");
                await js.InvokeVoidAsync("sessionStateStorage.set", CleSessionLegacy, "");
            }
            catch { }
        }
        OnChange?.Invoke();
    }

    /// <summary>
    /// Met à jour les informations du citoyen connecté après modification de ses coordonnées
    /// </summary>
    public void MettreAJourCoordonnees(string prenom, string nom, string telephone)
    {
        if (CitoyenConnecte != null)
        {
            CitoyenConnecte.Prenom = prenom;
            CitoyenConnecte.Nom = nom;
            CitoyenConnecte.Telephone = telephone;
            OnChange?.Invoke();
        }
    }
}
