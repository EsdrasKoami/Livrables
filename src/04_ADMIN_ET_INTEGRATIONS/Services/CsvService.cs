using System.Text;
using EngagementCitoyen.Backend.Services;
using EngagementCitoyen.Web.Admin.Models;

namespace EngagementCitoyen.Admin.Services;

/// <summary>
/// Implémentation du service d'exportation CSV des présences.
/// Conforme à IntegrationContrat.md (Module 4) et à la Loi 25 (limitation stricte aux noms et prénoms).
/// </summary>
public class CsvService : ICsvService
{
    private const string EnTeteCsv = "Prénom,Nom";

    public string GenererCsv(IEnumerable<ParticipantAdmin> participants)
    {
        ArgumentNullException.ThrowIfNull(participants);
        return GenererCsv(participants.Select(p => (p.Prenom, p.Nom)));
    }

    public string GenererCsv(IEnumerable<(string Prenom, string Nom)> participants)
    {
        ArgumentNullException.ThrowIfNull(participants);

        var sb = new StringBuilder();
        sb.AppendLine(EnTeteCsv);

        foreach (var (prenom, nom) in participants)
        {
            var prenomEchappe = EchapperChampCsv(prenom);
            var nomEchappe = EchapperChampCsv(nom);
            sb.AppendLine($"{prenomEchappe},{nomEchappe}");
        }

        return sb.ToString();
    }

    public byte[] GenererCsvBytes(IEnumerable<ParticipantAdmin> participants)
    {
        var csvString = GenererCsv(participants);
        var utf8SansBom = Encoding.UTF8.GetBytes(csvString);
        var bom = Encoding.UTF8.GetPreamble();

        var resultat = new byte[bom.Length + utf8SansBom.Length];
        Buffer.BlockCopy(bom, 0, resultat, 0, bom.Length);
        Buffer.BlockCopy(utf8SansBom, 0, resultat, bom.Length, utf8SansBom.Length);

        return resultat;
    }

    private static string EchapperChampCsv(string? valeur)
    {
        if (string.IsNullOrEmpty(valeur))
            return string.Empty;

        var texte = valeur.Trim();
        bool necessiteGuillemets = texte.Contains(',') ||
                                  texte.Contains(';') ||
                                  texte.Contains('"') ||
                                  texte.Contains('\n') ||
                                  texte.Contains('\r');

        if (necessiteGuillemets)
        {
            return $"\"{texte.Replace("\"", "\"\"")}\"";
        }

        return texte;
    }
}

