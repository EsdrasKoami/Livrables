using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Web.Models;

public class Inscription
{
    [Required]
    public string NomComplet { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Courriel { get; set; } = string.Empty;

    [Required]
    public string Telephone { get; set; } = string.Empty;
}