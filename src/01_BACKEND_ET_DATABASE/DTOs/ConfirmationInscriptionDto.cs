using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// Confirmation de réservation temporaire par un citoyen
/// </summary>
public class ConfirmationInscriptionDto
{
    [Required(ErrorMessage = "Le jeton de réservation est obligatoire.")]
    public string JetonReservation { get; set; } = string.Empty;
    public string ReservationToken
    {
        get => JetonReservation;
        set => JetonReservation = value;
    }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MinLength(2, ErrorMessage = "Le nom doit comporter au moins 2 caractères.")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [MinLength(2, ErrorMessage = "Le prénom doit comporter au moins 2 caractères.")]
    public string Prenom { get; set; } = string.Empty;

    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "L'adresse courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le format du courriel est invalide.")]
    public string Courriel { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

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
