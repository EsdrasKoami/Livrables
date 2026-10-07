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
        var utilisateur = await _context.Utilisateurs
            .SingleOrDefaultAsync(u => u.Identifiant == courriel);

        if (utilisateur is null)
        {
            return false;
        }

        if (utilisateur.Role != "Gestionnaire")
        {
            return false;
        }

        var passwordHasher = new PasswordHasher<Utilisateur>();

        var resultat = passwordHasher.VerifyHashedPassword(
            utilisateur,
            utilisateur.MotDePasseHash,
            motDePasse);

        return resultat != PasswordVerificationResult.Failed;
    }

}

