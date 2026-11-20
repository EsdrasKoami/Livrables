using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Web.Models;

public class Inscription
{
    public const string NomRegexPattern = @"^[a-zA-ZÀ-ÿ\u00C0-\u017F]+([ '-][a-zA-ZÀ-ÿ\u00C0-\u017F]+)*$";
    public const string CourrielRegexPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
    public const string TelephoneRegexPattern = @"^(\+?[0-9]{1,3}[-.\s]?)?(\(?[0-9]{3}\)?[-.\s]?)?[0-9]{3}[-.\s]?[0-9]{4}$";

    [Required(ErrorMessage = "Le prénom est obligatoire.", AllowEmptyStrings = false)]
    [MinLength(2, ErrorMessage = "Le prénom doit comporter au moins 2 caractères.")]
    [MaxLength(50, ErrorMessage = "Le prénom ne doit pas dépasser 50 caractères.")]
    [RegularExpression(NomRegexPattern, ErrorMessage = "Le prénom ne peut contenir que des lettres, tirets et apostrophes (pas de chiffres ni de caractères spéciaux).")]
    public string Prenom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le nom est obligatoire.", AllowEmptyStrings = false)]
    [MinLength(2, ErrorMessage = "Le nom doit comporter au moins 2 caractères.")]
    [MaxLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
    [RegularExpression(NomRegexPattern, ErrorMessage = "Le nom ne peut contenir que des lettres, tirets et apostrophes (pas de chiffres ni de caractères spéciaux).")]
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

    [Required(ErrorMessage = "L'adresse courriel est obligatoire.", AllowEmptyStrings = false)]
    [MaxLength(100, ErrorMessage = "L'adresse courriel ne doit pas dépasser 100 caractères.")]
    [EmailAddress(ErrorMessage = "Veuillez entrer une adresse courriel valide (ex: citoyen@domaine.ca).")]
    [RegularExpression(CourrielRegexPattern, ErrorMessage = "Veuillez entrer une adresse courriel valide (ex: citoyen@domaine.ca).")]
    public string Courriel { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Le numéro de téléphone ne doit pas dépasser 20 caractères.")]
    [RegularExpression(TelephoneRegexPattern, ErrorMessage = "Format de téléphone invalide (ex: 819-555-1234).")]
    public string? Telephone { get; set; }

    /// <summary>
    /// Nombre de places réservées (inscription familiale/groupe 1 à 4).
    /// </summary>
    [Range(1, 4, ErrorMessage = "Le nombre de places doit être compris entre 1 et 4.")]
    public int NombrePlaces { get; set; } = 1;

    /// <summary>
    /// Besoins particuliers, allergies ou consignes d'accessibilité (PMR).
    /// </summary>
    [MaxLength(500, ErrorMessage = "La description des besoins ne doit pas dépasser 500 caractères.")]
    public string? BesoinsParticuliers { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Vous devez accepter la politique de confidentialité (Loi 25) pour vous inscrire.")]
    public bool AcceptePolitique { get; set; }

    // Honeypot anti-spam
    public string? CodePostalRobot { get; set; }
}