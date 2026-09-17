using System.ComponentModel.DataAnnotations;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// 5. Historique et Documents : Table Logs Audit
/// Horodatage des actions critiques (création/annulation d'activité).
/// </summary>
public class LogAudit
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Action { get; set; } = string.Empty;

    [MaxLength(100)]
    public string EntiteConcernee { get; set; } = "Activité";

    public int? EntiteId { get; set; }

    public string Details { get; set; } = string.Empty;

    // Horodatage de l'action critique
    public DateTime DateAction { get; set; } = DateTime.UtcNow;

    [MaxLength(150)]
    public string Auteur { get; set; } = "Gestionnaire";
}

public class AuditLog : LogAudit
{
}
