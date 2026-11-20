using EngagementCitoyen.Backend.Enums;

namespace EngagementCitoyen.Backend.Entities;

/// <summary>
/// 3. Entité : Inscription
/// Lien entre une Activité et un Citoyen (Demande de participation).
/// </summary>
public class Inscription
{
    public int Id { get; set; }

    // ID_Activite : Référence vers l'Activité (FK)
    public int ActiviteId { get; set; }
    public Activite Activite { get; set; } = null!;

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int ID_Activite
    {
        get => ActiviteId;
        set => ActiviteId = value;
    }

    // ID_Citoyen : Référence vers le Citoyen (FK - nullable lors du gel temporaire de 10 min)
    public int? CitoyenId { get; set; }
    public Citoyen? Citoyen { get; set; }

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int? ID_Citoyen
    {
        get => CitoyenId;
        set => CitoyenId = value;
    }

    // DateInscription : Horodatage de la soumission (exigence officielle)
    public DateTime DateInscription { get; set; } = DateTime.UtcNow;

    // Statut : Confirmée, Annulée (exigence officielle) + EnAttente (gel 10 min)
    public StatutInscription Statut { get; set; } = StatutInscription.EnAttente;

    // Gestion du gel temporaire de place (10 minutes)
    public string ReservationToken { get; set; } = Guid.NewGuid().ToString("N");

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string JetonReservation
    {
        get => ReservationToken;
        set => ReservationToken = value;
    }

    public DateTime DateExpiration { get; set; }

    // Jeton unique et sécurisé pour permettre l'annulation autonome par le citoyen (sans compte)
    public string JetonAnnulation { get; set; } = Guid.NewGuid().ToString("N");

    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public string CancellationCode
    {
        get => JetonAnnulation;
        set => JetonAnnulation = value;
    }

    /// <summary>
    /// Nombre de billets réservés lors d'une démarche familiale ou de groupe (Ajout fonctionnel No 17).
    /// </summary>
    public int NombrePlaces { get; set; } = 1;

    /// <summary>
    /// Besoins particuliers, allergies ou consignes d'accessibilité (Ajout fonctionnel No 10).
    /// </summary>
    public string? BesoinsParticuliers { get; set; }

    /// <summary>
    /// Statut d'émargement et pointage sur le terrain : Inscrit, Present, Absent, Retard (Ajout fonctionnel No 30).
    /// </summary>
    public string StatutPresence { get; set; } = "Inscrit";
}
