using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// Confirmation de réservation temporaire par un citoyen avec validation stricte
/// </summary>
public class ConfirmationInscriptionDto
{
    public const string NomRegexPattern = @"^[a-zA-ZÀ-ÿ\u00C0-\u017F]+([ '-][a-zA-ZÀ-ÿ\u00C0-\u017F]+)*$";
    public const string CourrielRegexPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
    public const string TelephoneRegexPattern = @"^(\+?[0-9]{1,3}[-.\s]?)?(\(?[0-9]{3}\)?[-.\s]?)?[0-9]{3}[-.\s]?[0-9]{4}$";

    [Required(ErrorMessage = "Le jeton de réservation est obligatoire.", AllowEmptyStrings = false)]
    [MaxLength(64, ErrorMessage = "Le jeton de réservation ne doit pas dépasser 64 caractères.")]
    public string JetonReservation { get; set; } = string.Empty;

    public string ReservationToken
    {
        get => JetonReservation;
        set => JetonReservation = value;
    }

    [Required(ErrorMessage = "Le nom est obligatoire.", AllowEmptyStrings = false)]
    [MinLength(2, ErrorMessage = "Le nom doit comporter au moins 2 caractères.")]
    [MaxLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
    [RegularExpression(NomRegexPattern, ErrorMessage = "Le nom contient des caractères invalides (les chiffres et caractères spéciaux dangereux ne sont pas autorisés).")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.", AllowEmptyStrings = false)]
    [MinLength(2, ErrorMessage = "Le prénom doit comporter au moins 2 caractères.")]
    [MaxLength(50, ErrorMessage = "Le prénom ne doit pas dépasser 50 caractères.")]
    [RegularExpression(NomRegexPattern, ErrorMessage = "Le prénom contient des caractères invalides (les chiffres et caractères spéciaux dangereux ne sont pas autorisés).")]
    public string Prenom { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "Le nom complet ne doit pas dépasser 100 caractères.")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse courriel est obligatoire.", AllowEmptyStrings = false)]
    [MaxLength(100, ErrorMessage = "L'adresse courriel ne doit pas dépasser 100 caractères.")]
    [EmailAddress(ErrorMessage = "Le format du courriel est invalide.")]
    [RegularExpression(CourrielRegexPattern, ErrorMessage = "Le format du courriel est invalide.")]
    public string Courriel { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Le numéro de téléphone ne doit pas dépasser 20 caractères.")]
    [RegularExpression(TelephoneRegexPattern, ErrorMessage = "Le format du numéro de téléphone est invalide.")]
    public string? Telephone { get; set; }

    /// <summary>
    /// Nombre de places demandées pour une inscription familiale ou de groupe (1 à 4).
    /// </summary>
    [Range(1, 4, ErrorMessage = "Le nombre de places doit être compris entre 1 et 4.")]
    public int NombrePlaces { get; set; } = 1;

    /// <summary>
    /// Besoins particuliers, allergies ou consignes d'accessibilité (PMR).
    /// </summary>
    [MaxLength(500, ErrorMessage = "Les besoins particuliers ne doivent pas dépasser 500 caractères.")]
    public string? BesoinsParticuliers { get; set; }

    public (string Nom, string Prenom) ObtenirIdentite()
    {
        if (!string.IsNullOrWhiteSpace(Nom) && !string.IsNullOrWhiteSpace(Prenom))
        {
            return (Nom.Trim(), Prenom.Trim());
        }

        var source = !string.IsNullOrWhiteSpace(NomComplet) ? NomComplet.Trim() : (Nom ?? Prenom ?? string.Empty).Trim();
        var parts = source.Split(' ', 2);
        if (parts.Length == 2)
        {
            return (parts[1].Trim(), parts[0].Trim());
        }
        return (source, string.Empty);
    }
}

public class ConfirmRegistrationRequest : ConfirmationInscriptionDto
{
}

public class ConfirmationInscriptionRequete : ConfirmationInscriptionDto
{
}
