using System.ComponentModel.DataAnnotations;
using EngagementCitoyen.Backend.DTOs;
using EngagementCitoyen.Web.Models;
using Xunit;

namespace EngagementCitoyen.Tests;

public class ValidationSecuriteFormulaireTests
{
    private static IList<ValidationResult> ValiderModele(object model)
    {
        var resultats = new List<ValidationResult>();
        var contexte = new ValidationContext(model, serviceProvider: null, items: null);
        Validator.TryValidateObject(model, contexte, resultats, validateAllProperties: true);
        return resultats;
    }

    #region 1. Tests des Espaces (Whitespace)

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Validation_NomOuPrenom_EspacesSeuls_DoitEchouer(string espaceSeul)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = espaceSeul,
            Nom = "Tremblay",
            Courriel = "jean.tremblay@v3r.ca"
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Prenom)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("   @v3r.ca")]
    public void Validation_Courriel_EspacesSeuls_DoitEchouer(string courrielInvalide)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Jean",
            Nom = "Tremblay",
            Courriel = courrielInvalide
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Courriel)));
    }

    #endregion

    #region 2. Tests des Nombres (Chiffres dans les noms et prénoms)

    [Theory]
    [InlineData("Jean123")]
    [InlineData("9999")]
    [InlineData("Robot-007")]
    [InlineData("Alexandre 2")]
    [InlineData("42")]
    public void Validation_PrenomAvecChiffres_DoitEchouer(string prenomAvecChiffres)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = prenomAvecChiffres,
            Nom = "Tremblay",
            Courriel = "test@v3r.ca"
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Prenom)));
    }

    [Theory]
    [InlineData("Tremblay99")]
    [InlineData("12345")]
    [InlineData("Dupont-01")]
    public void Validation_NomAvecChiffres_DoitEchouer(string nomAvecChiffres)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Jean",
            Nom = nomAvecChiffres,
            Courriel = "test@v3r.ca"
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Nom)));
    }

    #endregion

    #region 3. Tests des Caractères Spéciaux & Attaques XSS / Injections

    [Theory]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("javascript:alert(1)")]
    [InlineData("'; DROP TABLE Citoyens; --")]
    [InlineData("Jean <style>")]
    [InlineData("Jean & Co")]
    [InlineData("Jean $Dollar")]
    [InlineData("Jean / Admin")]
    [InlineData("Jean {test}")]
    public void Validation_PrenomEtNom_AttaqueXssOuCaracteresDangereux_DoitEchouer(string chargeUtile)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = chargeUtile,
            Nom = chargeUtile,
            Courriel = "test@v3r.ca"
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Prenom)));
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Nom)));
    }

    [Theory]
    [InlineData("Jean-François", "Tremblay")]
    [InlineData("Marie-Ève", "Bélanger")]
    [InlineData("Éléonore", "d'Ormesson")]
    [InlineData("François", "Saint-Germain")]
    [InlineData("Zoë", "L'Archevêque")]
    [InlineData("Noémie", "Gagnon-Roy")]
    [InlineData("Anne Sophie", "De La Durantaye")]
    [InlineData("Mathieu", "O'Connor")]
    public void Validation_NomsAccentsEtTiretsFrancais_DoitReussir(string prenomValide, string nomValide)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = prenomValide,
            Nom = nomValide,
            Courriel = "citoyen.valide@v3r.ca",
            Telephone = "819-555-1234"
        };

        var resultats = ValiderModele(dto);
        Assert.Empty(resultats);
    }

    #endregion

    #region 4. Tests des Numéros de Téléphone

    [Theory]
    [InlineData("819-555-1234")]
    [InlineData("(819) 555-1234")]
    [InlineData("8195551234")]
    [InlineData("+1 819 555 1234")]
    [InlineData("+1-819-555-1234")]
    public void Validation_TelephoneValide_DoitReussir(string telValide)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Jean",
            Nom = "Tremblay",
            Courriel = "test@v3r.ca",
            Telephone = telValide
        };

        var resultats = ValiderModele(dto);
        Assert.Empty(resultats);
    }

    [Theory]
    [InlineData("819-APPEL-MOI")]
    [InlineData("<script>")]
    [InlineData("12345")]
    [InlineData("819-555-1234 ext 999999999999999999")]
    public void Validation_TelephoneInvalide_DoitEchouer(string telInvalide)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = "Jean",
            Nom = "Tremblay",
            Courriel = "test@v3r.ca",
            Telephone = telInvalide
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Telephone)));
    }

    #endregion

    #region 5. Tests de Dépassement de Capacité / Longueur (Buffer & DoS)

    [Fact]
    public void Validation_DepassementLongueur_DoitEchouer()
    {
        var nomTropLong = new string('A', 51);
        var courrielTropLong = new string('a', 95) + "@v3r.ca"; // > 100 caractères

        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = nomTropLong,
            Nom = nomTropLong,
            Courriel = courrielTropLong
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Prenom)));
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Nom)));
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Courriel)));
    }

    #endregion

    #region 6. Tests du Modèle Frontend Inscription

    [Theory]
    [InlineData("Émilie", "Bélanger", "emilie@v3r.ca", "819-555-0000", true)]
    [InlineData("Jean123", "Tremblay", "jean@v3r.ca", null, false)]
    [InlineData("<script>", "Tremblay", "jean@v3r.ca", null, false)]
    [InlineData("Jean", "Tremblay", "courriel-invalide", null, false)]
    public void Validation_ModeleFrontend_DoitRespecterLesRegles(string prenom, string nom, string courriel, string? tel, bool attenduValide)
    {
        var frontendModel = new Inscription
        {
            Prenom = prenom,
            Nom = nom,
            Courriel = courriel,
            Telephone = tel,
            AcceptePolitique = true
        };

        var resultats = ValiderModele(frontendModel);
        if (attenduValide)
        {
            Assert.Empty(resultats);
        }
        else
        {
            Assert.NotEmpty(resultats);
        }
    }

    #endregion

    #region 7. Tests des Emojis et Caractères de Contrôle

    [Theory]
    [InlineData("Jean 😀")]
    [InlineData("🎉")]
    [InlineData("Jean\0Null")]
    [InlineData("Jean\r\nInject")]
    public void Validation_EmojisEtCaracteresControle_DoitEchouer(string payload)
    {
        var dto = new DemandeInscriptionDto
        {
            ActiviteId = 1,
            Prenom = payload,
            Nom = "Tremblay",
            Courriel = "test@v3r.ca"
        };

        var resultats = ValiderModele(dto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(DemandeInscriptionDto.Prenom)));
    }

    #endregion

    #region 8. Tests de DTO ConfirmationInscriptionDto

    [Fact]
    public void Validation_ConfirmationDto_ChampsValides_DoitReussir()
    {
        var confirmDto = new ConfirmationInscriptionDto
        {
            ReservationToken = "abc123def4567890abcdef1234567890",
            Prenom = "Marc-Antoine",
            Nom = "Lévesque",
            Courriel = "marc.levesque@v3r.ca",
            Telephone = "(819) 374-1234"
        };

        var resultats = ValiderModele(confirmDto);
        Assert.Empty(resultats);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Jean123")]
    [InlineData("<svg onload=alert(1)>")]
    public void Validation_ConfirmationDto_PrenomInvalide_DoitEchouer(string prenomInvalide)
    {
        var confirmDto = new ConfirmationInscriptionDto
        {
            ReservationToken = "abc123def4567890",
            Prenom = prenomInvalide,
            Nom = "Lévesque",
            Courriel = "marc.levesque@v3r.ca"
        };

        var resultats = ValiderModele(confirmDto);
        Assert.NotEmpty(resultats);
        Assert.Contains(resultats, r => r.MemberNames.Contains(nameof(ConfirmationInscriptionDto.Prenom)));
    }

    #endregion
}
