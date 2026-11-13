using EngagementCitoyen.Admin.Services;
using EngagementCitoyen.Web.Admin.Models;
using System.Text;
using Xunit;

namespace EngagementCitoyen.Tests;

public class CsvServiceTests
{
    [Fact]
    public void GenererCsv_AvecParticipants_ProduitEnTeteEtLignesCorrectes()
    {
        var service = new CsvService();
        var participants = new List<ParticipantAdmin>
        {
            new() { Prenom = "Jean", Nom = "Tremblay", Courriel = "jean.tremblay@v3r.ca", DateInscription = DateTime.UtcNow },
            new() { Prenom = "Sophie", Nom = "Roy", Courriel = "sophie.roy@v3r.ca", DateInscription = DateTime.UtcNow }
        };

        var csv = service.GenererCsv(participants);
        var lignes = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lignes.Length);
        Assert.Equal("Prénom,Nom", lignes[0]);
        Assert.Equal("Jean,Tremblay", lignes[1]);
        Assert.Equal("Sophie,Roy", lignes[2]);

        // Vérification de conformité stricte Loi 25 : aucun renseignement confidentiel (courriel, date)
        Assert.DoesNotContain("jean.tremblay@v3r.ca", csv);
        Assert.DoesNotContain("sophie.roy@v3r.ca", csv);
    }

    [Fact]
    public void GenererCsv_ListeVide_ProduitUniquementEnTete()
    {
        var service = new CsvService();
        var participants = new List<ParticipantAdmin>();

        var csv = service.GenererCsv(participants);
        var lignes = csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        Assert.Single(lignes);
        Assert.Equal("Prénom,Nom", lignes[0]);
    }

    [Fact]
    public void GenererCsv_EchappeVirgulesEtGuillemets()
    {
        var service = new CsvService();
        var participants = new List<ParticipantAdmin>
        {
            new() { Prenom = "Jean, Jr.", Nom = "O'Connor \"L'Ancien\"" }
        };

        var csv = service.GenererCsv(participants);

        Assert.Contains("\"Jean, Jr.\"", csv);
        Assert.Contains("\"O'Connor \"\"L'Ancien\"\"\"", csv);
    }

    [Fact]
    public void GenererCsvBytes_InclutBOMUtf8PourExcel()
    {
        var service = new CsvService();
        var participants = new List<ParticipantAdmin>
        {
            new() { Prenom = "Émilie", Nom = "Bélanger" }
        };

        var bytes = service.GenererCsvBytes(participants);

        // UTF-8 BOM : 0xEF, 0xBB, 0xBF
        Assert.True(bytes.Length >= 3);
        Assert.Equal(0xEF, bytes[0]);
        Assert.Equal(0xBB, bytes[1]);
        Assert.Equal(0xBF, bytes[2]);

        var texte = Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
        Assert.Contains("Émilie,Bélanger", texte);
    }

    [Fact]
    public void GenererCsv_ArgumentNull_LanceArgumentNullException()
    {
        var service = new CsvService();
        Assert.Throws<ArgumentNullException>(() => service.GenererCsv((IEnumerable<ParticipantAdmin>)null!));
    }
}

