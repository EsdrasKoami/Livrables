using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Maintient l'état d'authentification et les coordonnées de la session active du citoyen.
/// Conforme à la Loi 25 : persistance locale sécurisée et pré-remplissage des formulaires municipaux.
/// </summary>
public class SessionCitoyenService
{
    private bool _initialise = false;

    public event Action? OnChange;

    public bool EstConnecte => CitoyenConnecte != null;

    public Citoyen? CitoyenConnecte { get; private set; }

    public string Courriel => CitoyenConnecte?.Courriel ?? string.Empty;

    public string Prenom => CitoyenConnecte?.Prenom ?? string.Empty;

    public string Nom => CitoyenConnecte?.Nom ?? string.Empty;

    public string NomComplet => CitoyenConnecte?.NomComplet ?? string.Empty;

    public string Telephone => CitoyenConnecte?.Telephone ?? string.Empty;

    /// <summary>
    /// Initialise la session citoyenne à partir du stockage local du navigateur
    /// </summary>
    public async Task InitialiserAsync(IJSRuntime js, AppDbContext dbContext)
    {
        if (_initialise) return;
        _initialise = true;

        try
        {
            var savedCourriel = await js.InvokeAsync<string?>("sessionStateStorage.get", "v3r_citoyen_courriel");
            if (!string.IsNullOrWhiteSpace(savedCourriel) && CitoyenConnecte == null)
            {
                var courrielNorm = savedCourriel.Trim().ToLowerInvariant();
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
        catch
        {
            // Tolérance si JSInterop n'est pas encore disponible
        }
    }

    /// <summary>
    /// Ouvre la session citoyenne et mémorise l'état localement
    /// </summary>
    public async Task OuvrirSessionAsync(Citoyen citoyen, IJSRuntime? js = null)
    {
        CitoyenConnecte = citoyen;
        if (js != null && !string.IsNullOrWhiteSpace(citoyen.Courriel))
        {
            try
            {
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_citoyen_courriel", citoyen.Courriel.ToLowerInvariant());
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
                await js.InvokeVoidAsync("sessionStateStorage.set", "v3r_citoyen_courriel", "");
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
