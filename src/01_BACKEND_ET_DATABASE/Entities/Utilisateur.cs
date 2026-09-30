using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// Gestionnaires de la Ville ayant accès à l'interface administrative.
/// </summary>
public class Utilisateur
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Identifiant { get; set; } = string.Empty;

    [Required]
    public string MotDePasseHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Role { get; set; } = "Gestionnaire";
}
