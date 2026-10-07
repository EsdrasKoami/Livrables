using EngagementCitoyen.Backend.Data;
using System;
using Microsoft.AspNetCore.Identity;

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

        return false;
    }
}
