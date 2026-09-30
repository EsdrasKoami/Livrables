using System.Net.Http.Json;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Shared.DTOs;

namespace EngagementCitoyen.Frontend.Services;

/// <summary>
/// Connecteur client HTTP vers l'API REST de la Ville de Trois-Rivières
/// </summary>
public class ActiviteApiClient
{
    private readonly HttpClient _http;

    public ActiviteApiClient(HttpClient http)
    {
        _http = http;
    }

    /// <summary>
    /// Récupère toutes les activités du catalogue (GET /api/activites)
    /// </summary>
    public async Task<List<ActiviteDto>> ObtenirToutesAsync()
    {
        try
        {
            var res = await _http.GetFromJsonAsync<List<ActiviteDto>>("api/activites");
            return res ?? new List<ActiviteDto>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur API (ObtenirToutes) : {ex.Message}");
            return new List<ActiviteDto>();
        }
    }

    /// <summary>
    /// Récupère la fiche détaillée d'une activité depuis l'API REST (GET /api/activites/{id})
    /// </summary>
    public async Task<EngagementCitoyen.Shared.DTOs.ActiviteDetailDto?> ObtenirDetailAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<EngagementCitoyen.Shared.DTOs.ActiviteDetailDto>($"api/activites/{id}");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Erreur lors de la récupération de l'activité #{id} : {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Réserve temporairement une place pour 10 minutes (POST /api/inscriptions/activites/{id}/reserver)
    /// </summary>
    public async Task<ReservationTemporaireDto?> ReserverPlaceAsync(int activiteId)
    {
        try
        {
            var res = await _http.PostAsync($"api/inscriptions/activites/{activiteId}/reserver", null);
            if (res.IsSuccessStatusCode)
            {
                return await res.Content.ReadFromJsonAsync<ReservationTemporaireDto>();
            }
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur API (ReserverPlace #{activiteId}) : {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Confirme la réservation temporaire avec les coordonnées du citoyen (POST /api/inscriptions/confirmer)
    /// </summary>
    public async Task<(bool Succes, string Message, ReponseInscriptionDto? Reponse)> ConfirmerInscriptionAsync(ConfirmationInscriptionDto requete)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/inscriptions/confirmer", requete);
            if (res.IsSuccessStatusCode)
            {
                var corps = await res.Content.ReadFromJsonAsync<ReponseInscriptionDto>();
                return (true, corps?.Message ?? "Inscription confirmée avec succès.", corps);
            }

            var errObj = await res.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            string messageErreur = errObj != null && errObj.TryGetValue("message", out var msg)
                ? msg.ToString() ?? "Erreur lors de la confirmation."
                : "Erreur lors de la confirmation.";

            return (false, messageErreur, null);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur de communication : {ex.Message}", null);
        }
    }

    /// <summary>
    /// Inscription directe d'un citoyen à une activité (POST /api/inscriptions)
    /// </summary>
    public async Task<(bool Succes, string Message, ReponseInscriptionDto? Reponse)> InscrireDirectAsync(DemandeInscriptionDto requete)
    {
        try
        {
            var res = await _http.PostAsJsonAsync("api/inscriptions", requete);
            if (res.IsSuccessStatusCode)
            {
                var corps = await res.Content.ReadFromJsonAsync<ReponseInscriptionDto>();
                return (true, corps?.Message ?? "Inscription confirmée avec succès.", corps);
            }

            var errObj = await res.Content.ReadFromJsonAsync<Dictionary<string, object>>();
            string messageErreur = errObj != null && errObj.TryGetValue("message", out var msg)
                ? msg.ToString() ?? "Erreur lors de l'inscription."
                : "Erreur lors de l'inscription.";

            return (false, messageErreur, null);
        }
        catch (Exception ex)
        {
            return (false, $"Erreur de communication : {ex.Message}", null);
        }
    }
}
