using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Web.Admin.Services;

public class ServiceAuthentificationAdmin
{
    private readonly AppDbContext _context;

    public ServiceAuthentificationAdmin(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> VerifierConnexionAsync(string courriel, string motDePasse)
    {
        var auth = await AuthentifierAsync(courriel, motDePasse);
        return auth.Valide;
    }


    public async Task<(bool Valide, string Identifiant, string Role)> AuthentifierAsync(
        string courriel,
        string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(courriel) ||
            string.IsNullOrWhiteSpace(motDePasse))
        {
            return (false, string.Empty, string.Empty);
        }

        var courrielNormalise = courriel.Trim().ToLowerInvariant();

        // Rechercher le compte dans la base de données.
        var utilisateur = await _context.Utilisateurs
            .SingleOrDefaultAsync(u =>
                u.Identifiant.ToLower() == courrielNormalise);

        if (utilisateur is null)
        {
            return (false, string.Empty, string.Empty);
        }

        // Accepter uniquement les rôles administratifs connus.
        var rolesValides = new[]
        {
        "Admin",
        "Gestionnaire",
        "Moderateur",
        "ResponsableActivite"
    };

        if (!rolesValides.Contains(
                utilisateur.Role,
                StringComparer.OrdinalIgnoreCase))
        {
            return (false, string.Empty, string.Empty);
        }

        if (string.IsNullOrWhiteSpace(utilisateur.MotDePasseHash))
        {
            return (false, string.Empty, string.Empty);
        }

        // Vérifier le mot de passe contre son hachage enregistré.
        var passwordHasher = new PasswordHasher<Utilisateur>();

        var resultat = passwordHasher.VerifyHashedPassword(
            utilisateur,
            utilisateur.MotDePasseHash,
            motDePasse);

        if (resultat == PasswordVerificationResult.Failed)
        {
            return (false, string.Empty, string.Empty);
        }

        return (true, utilisateur.Identifiant, utilisateur.Role);
    }

}
