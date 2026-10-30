using System.Text.Encodings.Web;
using EngagementCitoyen.Backend.DTOs;

namespace EngagementCitoyen.Web.Models;

/// <summary>
/// Utilitaire universel pour la génération de liens et fichiers de calendrier
/// Compatible avec Google Agenda, Microsoft Outlook (Live / 365) et Apple Calendar / iCal (.ics universel RFC 5545).
/// </summary>
public static class CalendrierHelper
{
    /// <summary>
    /// Génère un lien direct d'ajout d'événement dans Google Agenda
    /// </summary>
    public static string GenererUrlGoogleCalendar(string titre, string description, string lieu, DateTime dateDebut, DateTime dateFin)
    {
        var titreEnc = Uri.EscapeDataString(titre ?? string.Empty);
        var detailsEnc = Uri.EscapeDataString($"{description ?? string.Empty}\n\nLieu : {lieu ?? string.Empty}\nVille de Trois-Rivières");
        var lieuEnc = Uri.EscapeDataString(lieu ?? string.Empty);

        var finEffective = dateFin > dateDebut ? dateFin : dateDebut.AddHours(2);
        var d1 = dateDebut.ToUniversalTime().ToString("yyyyMMddTHHmmssZ");
        var d2 = finEffective.ToUniversalTime().ToString("yyyyMMddTHHmmssZ");

        return $"https://calendar.google.com/calendar/render?action=TEMPLATE&text={titreEnc}&dates={d1}/{d2}&details={detailsEnc}&location={lieuEnc}";
    }

    /// <summary>
    /// Génère un lien direct d'ajout d'événement dans Microsoft Outlook (Web / Office 365 / Live)
    /// </summary>
    public static string GenererUrlOutlook(string titre, string description, string lieu, DateTime dateDebut, DateTime dateFin)
    {
        var titreEnc = Uri.EscapeDataString(titre ?? string.Empty);
        var detailsEnc = Uri.EscapeDataString($"{description ?? string.Empty}\n\nLieu : {lieu ?? string.Empty}\nVille de Trois-Rivières");
        var lieuEnc = Uri.EscapeDataString(lieu ?? string.Empty);

        var finEffective = dateFin > dateDebut ? dateFin : dateDebut.AddHours(2);
        var d1 = Uri.EscapeDataString(dateDebut.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));
        var d2 = Uri.EscapeDataString(finEffective.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"));

        return $"https://outlook.live.com/calendar/0/deeplink/compose?path=%2Fcalendar%2Faction%2Fcompose&rru=addevent&subject={titreEnc}&startdt={d1}&enddt={d2}&body={detailsEnc}&location={lieuEnc}";
    }

    /// <summary>
    /// Génère l'URL relative de téléchargement du fichier iCalendar standard (.ics RFC 5545)
    /// Nativité Apple Calendar (iOS/macOS) et compatibilité hors-ligne universelle (Android, Windows, Linux)
    /// </summary>
    public static string GenererUrlIcs(int activiteId)
    {
        return $"/api/activites/{activiteId}/calendrier.ics";
    }

    // --- Surcharges pour ActiviteAffichage ---

    public static string GenererUrlGoogleCalendar(ActiviteAffichage a, bool estAnglais = false)
    {
        var finEffective = a.DateFin != default ? a.DateFin : a.Date.AddHours(2);
        return GenererUrlGoogleCalendar(
            a.ObtenirTitre(estAnglais),
            a.ObtenirDescription(estAnglais),
            a.Adresse,
            a.Date,
            finEffective);
    }

    public static string GenererUrlOutlook(ActiviteAffichage a, bool estAnglais = false)
    {
        var finEffective = a.DateFin != default ? a.DateFin : a.Date.AddHours(2);
        return GenererUrlOutlook(
            a.ObtenirTitre(estAnglais),
            a.ObtenirDescription(estAnglais),
            a.Adresse,
            a.Date,
            finEffective);
    }

    // --- Surcharges pour ActiviteDetailDto ---

    public static string GenererUrlGoogleCalendar(ActiviteDetailDto a, bool estAnglais = false)
    {
        var finEffective = a.DateHeure.AddHours(2);
        return GenererUrlGoogleCalendar(
            TraductionActiviteHelper.TraduireTitre(a.Titre, estAnglais),
            TraductionActiviteHelper.TraduireDescription(a.Description, estAnglais),
            a.Lieu,
            a.DateHeure,
            finEffective);
    }

    public static string GenererUrlOutlook(ActiviteDetailDto a, bool estAnglais = false)
    {
        var finEffective = a.DateHeure.AddHours(2);
        return GenererUrlOutlook(
            TraductionActiviteHelper.TraduireTitre(a.Titre, estAnglais),
            TraductionActiviteHelper.TraduireDescription(a.Description, estAnglais),
            a.Lieu,
            a.DateHeure,
            finEffective);
    }
}
