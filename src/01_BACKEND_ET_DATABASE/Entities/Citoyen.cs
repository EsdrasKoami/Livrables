using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// 2. Entité : Citoyen
/// Informations sur le citoyen participant aux activités de la Ville.
/// </summary>
public class Citoyen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    // Nom complet calculé pour affichage et compatibilité
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string NomComplet
    {
        get => $"{Prenom} {Nom}".Trim();
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var parts = value.Trim().Split(' ', 2);
                if (parts.Length == 2)
                {
                    Prenom = parts[0];
                    Nom = parts[1];
                }
                else
                {
                    Nom = parts[0];
                }
            }
        }
    }

    [Required(ErrorMessage = "Le courriel est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format de courriel invalide.")]
    public string Courriel { get; set; } = string.Empty;

    public string Telephone { get; set; } = string.Empty;

    /// <summary>
    /// Empreinte de hachage sécurisée du mot de passe pour la connexion citoyenne
    /// </summary>
    public string? MotDePasseHash { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;

    public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
}
