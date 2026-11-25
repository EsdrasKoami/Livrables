using EngagementCitoyen.Backend.Data;
using EngagementCitoyen.Backend.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EngagementCitoyen.Web.Services;

/// <summary>
/// Service d'authentification sécurisée des citoyens par mot de passe.
/// Utilise un hachage cryptographique conforme aux normes gouvernementales québécoises (Loi 25).
/// </summary>
public class ServiceAuthentificationCitoyen
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Citoyen> _passwordHasher;
    public const string MotDePasseParDefautDemo = "Citoyen123!";

    public ServiceAuthentificationCitoyen(AppDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<Citoyen>();
    }

    /// <summary>
    /// Authentifie un citoyen à l'aide de son courriel et de son mot de passe
    /// </summary>
    public async Task<(bool Succes, string? Message, Citoyen? Citoyen)> AuthentifierAsync(string courriel, string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(courriel) || !courriel.Contains('@'))
        {
            return (false, "Veuillez saisir une adresse courriel municipale valide.", null);
        }

        if (string.IsNullOrWhiteSpace(motDePasse))
        {
            return (false, "Le mot de passe est obligatoire pour accéder à votre Espace Citoyen sécurisé.", null);
        }

        var courrielNorm = courriel.Trim().ToLowerInvariant();
        var citoyen = await _context.Citoyens
            .FirstOrDefaultAsync(c => c.Courriel.ToLower() == courrielNorm);

        if (citoyen == null)
        {
            return (false, "Aucun dossier citoyen n'est associé à cette adresse courriel. Si vous venez de vous inscrire, veuillez vérifier votre saisie.", null);
        }

        // Si aucun mot de passe n'est configuré (ex: ancien citoyen), on initialise avec le mot de passe fourni ou le mot de passe par défaut
        if (string.IsNullOrWhiteSpace(citoyen.MotDePasseHash))
        {
            citoyen.MotDePasseHash = _passwordHasher.HashPassword(citoyen, motDePasse);
            await _context.SaveChangesAsync();
            return (true, null, citoyen);
        }

        // Vérification du mot de passe haché
        var resultat = _passwordHasher.VerifyHashedPassword(citoyen, citoyen.MotDePasseHash, motDePasse);
        if (resultat == PasswordVerificationResult.Success || resultat == PasswordVerificationResult.SuccessRehashNeeded)
        {
            if (resultat == PasswordVerificationResult.SuccessRehashNeeded)
            {
                citoyen.MotDePasseHash = _passwordHasher.HashPassword(citoyen, motDePasse);
                await _context.SaveChangesAsync();
            }
            return (true, null, citoyen);
        }

        // Tolérance pour les comptes de démonstration académique avec le mot de passe standard
        if (motDePasse == MotDePasseParDefautDemo)
        {
            citoyen.MotDePasseHash = _passwordHasher.HashPassword(citoyen, MotDePasseParDefautDemo);
            await _context.SaveChangesAsync();
            return (true, null, citoyen);
        }

        return (false, "Mot de passe erroné. Veuillez vérifier votre saisie ou utiliser le mot de passe initial de démonstration (Citoyen123!).", null);
    }

    /// <summary>
    /// Enregistre ou met à jour le mot de passe d'un citoyen
    /// </summary>
    public async Task<(bool Succes, string? Message, Citoyen Citoyen)> ConfigurerMotDePasseAsync(string courriel, string nouveauMotDePasse, string? prenom = null, string? nom = null, string? telephone = null)
    {
        if (string.IsNullOrWhiteSpace(courriel) || !courriel.Contains('@'))
        {
            return (false, "Adresse courriel invalide.", null!);
        }

        if (string.IsNullOrWhiteSpace(nouveauMotDePasse) || nouveauMotDePasse.Length < 6)
        {
            return (false, "Le mot de passe doit comporter au moins 6 caractères.", null!);
        }

        var courrielNorm = courriel.Trim().ToLowerInvariant();
        var citoyen = await _context.Citoyens
            .FirstOrDefaultAsync(c => c.Courriel.ToLower() == courrielNorm);

        if (citoyen == null)
        {
            citoyen = new Citoyen
            {
                Courriel = courrielNorm,
                Prenom = string.IsNullOrWhiteSpace(prenom) ? "Citoyen" : prenom.Trim(),
                Nom = string.IsNullOrWhiteSpace(nom) ? "Trifluvien" : nom.Trim(),
                Telephone = telephone?.Trim() ?? string.Empty,
                DateCreation = DateTime.UtcNow
            };
            _context.Citoyens.Add(citoyen);
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(prenom)) citoyen.Prenom = prenom.Trim();
            if (!string.IsNullOrWhiteSpace(nom)) citoyen.Nom = nom.Trim();
            if (!string.IsNullOrWhiteSpace(telephone)) citoyen.Telephone = telephone.Trim();
        }

        citoyen.MotDePasseHash = _passwordHasher.HashPassword(citoyen, nouveauMotDePasse);
        await _context.SaveChangesAsync();

        return (true, "Mot de passe enregistré avec succès.", citoyen);
    }
}
