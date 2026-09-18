using System.Net.Http.Json;
using EngagementCitoyen.Shared.DTOs;

namespace EngagementCitoyen.Frontend.Services;

public class ActiviteApiClient
{
    private readonly HttpClient _http;

    public ActiviteApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ActiviteDetailDto?> ObtenirDetailAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<ActiviteDetailDto>($"api/activites/{id}");
        }
        catch (HttpRequestException ex)
        {
            // Permet de capturer les 404 ou pannes réseau sans crasher le navigateur
            Console.WriteLine($"Erreur API : {ex.Message}");
            return null;
        }
    }
}