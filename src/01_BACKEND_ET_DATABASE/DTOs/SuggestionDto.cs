using System;

namespace EngagementCitoyen.Backend.DTOs;

public class SuggestionDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Categorie { get; set; } = string.Empty;
    public string Quartier { get; set; } = string.Empty;
    public int NombreVotes { get; set; }
    public DateTime DateCreation { get; set; }
    public bool EstApprouvee { get; set; }
}
