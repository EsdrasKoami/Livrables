using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.DTOs;

public class RegisterRequest
{
    [Required(ErrorMessage = "L'identifiant de l'activité est obligatoire.")]
    public int ActiviteId { get; set; }

    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string NomComplet { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Le format du courriel est invalide.")]
    public string Courriel { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Le format du numéro de téléphone est invalide.")]
    public string Telephone { get; set; } = string.Empty;
}
