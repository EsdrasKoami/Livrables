using System.Collections.Generic;
using EngagementCitoyen.Web.Admin.Models;

namespace EngagementCitoyen.Backend.Services;

/// <summary>
/// Contrat de service pour l'exportation des listes de participants au format CSV.
/// Conforme aux spécifications du projet (IntegrationContrat.md) et aux exigences de la Loi 25 :
/// Exporte uniquement le prénom et le nom nécessaires à la feuille d'émargement terrain,
/// sans exposer les courriels, téléphones ou métadonnées confidentielles.
/// </summary>
public interface ICsvService
{
    /// <summary>
    /// Génère le contenu d'un fichier CSV à partir d'une liste de participants administratifs.
    /// Format de sortie : Prénom,Nom avec encodage UTF-8.
    /// </summary>
    /// <param name="participants">Liste des participants inscrits</param>
    /// <returns>Chaîne CSV avec ligne d'en-tête suivie d'une ligne par participant</returns>
    string GenererCsv(IEnumerable<ParticipantAdmin> participants);

    /// <summary>
    /// Génère le contenu d'un fichier CSV à partir de paires (Prénom, Nom).
    /// </summary>
    /// <param name="participants">Séquence de tuples (Prénom, Nom)</param>
    /// <returns>Chaîne CSV formatée</returns>
    string GenererCsv(IEnumerable<(string Prenom, string Nom)> participants);

    /// <summary>
    /// Génère les octets d'un fichier CSV avec préfixe UTF-8 BOM pour ouverture directe sans altération d'accents dans Microsoft Excel.
    /// </summary>
    /// <param name="participants">Liste des participants inscrits</param>
    /// <returns>Tableau d'octets UTF-8 avec BOM</returns>
    byte[] GenererCsvBytes(IEnumerable<ParticipantAdmin> participants);
}

