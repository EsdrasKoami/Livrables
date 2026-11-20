using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.DTOs;

/// <summary>
/// DTO pour la mise à jour du pointage d'un participant sur le terrain (No 30).
/// </summary>
public class MiseAJourPresenceDto
{
    [Required(ErrorMessage = "Le statut de présence est obligatoire.")]
    public string StatutPresence { get; set; } = "Inscrit";
}
