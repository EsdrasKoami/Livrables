using System;
using System.Collections.Generic;

namespace EngagementCitoyen.Backend.DTOs;

public class MesInscriptionsDto
{
    public string CourrielCitoyen { get; set; } = string.Empty;
    public string NomComplet { get; set; } = string.Empty;
    public List<InscriptionItemDto> InscriptionsActives { get; set; } = new();
    public List<InscriptionItemDto> InscriptionsEnAttente { get; set; } = new();
    public List<InscriptionItemDto> InscriptionsPassees { get; set; } = new();
}

public class InscriptionItemDto
{
    public int InscriptionId { get; set; }
    public int ActiviteId { get; set; }
    public string TitreActivite { get; set; } = string.Empty;
    public string OrganisationNom { get; set; } = string.Empty;
    public string Lieu { get; set; } = string.Empty;
    public DateTime DateHeure { get; set; }
    public string Statut { get; set; } = string.Empty;
    public string StatutPresence { get; set; } = "Inscrit";
    public int NombrePlaces { get; set; } = 1;
    public string ReservationToken { get; set; } = string.Empty;
    public DateTime? DateExpiration { get; set; }
    public int PositionFileAttente { get; set; }
    public string JetonAnnulation { get; set; } = string.Empty;
    public string? CalendrierIcsUrl { get; set; }
}
