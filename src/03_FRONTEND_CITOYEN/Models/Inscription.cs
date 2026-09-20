using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Web.Models;

public class Inscription
{
    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; set; } = string.Empty;

    public string NomComplet
    {
        get => $"{Prenom} {Nom}".Trim();
        set
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var parts = value.Trim().Split(' ', 2);
            Prenom = parts[0];
            Nom = parts.Length > 1 ? parts[1] : string.Empty;
        }
    }

    [Required(ErrorMessage = "L'adresse courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Veuillez entrer une adresse courriel valide.")]
    public string Courriel { get; set; } = string.Empty;

    // Non obligatoire dans le MVP
    public string? Telephone { get; set; }
}