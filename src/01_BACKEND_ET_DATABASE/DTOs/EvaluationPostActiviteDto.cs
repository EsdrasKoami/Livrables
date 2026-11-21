namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// DTO pour les évaluations et sondages postactivité (Ajout No 39).
/// </summary>
public class EvaluationPostActiviteDto
{
    public int Note { get; set; } = 5;
    public List<string>? Criteres { get; set; } = new();
    public string? Commentaire { get; set; }
}
