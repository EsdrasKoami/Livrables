using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Entities;

namespace EngagementCitoyen.Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // 1. Entité : Activité
    public DbSet<Activite> Activites => Set<Activite>();

    // 2. Entité : Citoyen
    public DbSet<Citoyen> Citoyens => Set<Citoyen>();

    // 3. Entité : Inscription
    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    // 4. Entité : Utilisateur (Admin)
    public DbSet<Utilisateur> Utilisateurs => Set<Utilisateur>();

    // 5. Historique et Documents : Logs Audit
    public DbSet<LogAudit> LogsAudit => Set<LogAudit>();
    public DbSet<LogAudit> AuditLogs => LogsAudit;

    // 6. Démocratie Participative : Boîte à idées citoyennes
    public DbSet<SuggestionCitoyenne> SuggestionsCitoyennes => Set<SuggestionCitoyenne>();
    public DbSet<SuggestionCitoyenne> Suggestions => SuggestionsCitoyennes;

    // 7. SaaS Multi-organisations / Multi-tenant
    public DbSet<Organisation> Organisations => Set<Organisation>();

    // 8. Paramétrage dynamique des fonctionnalités (Feature Flags)
    public DbSet<ParametreFonctionnalite> ParametresFonctionnalites => Set<ParametreFonctionnalite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration explicite des tables selon le document de la Ville
        modelBuilder.Entity<Activite>().ToTable("Activites");
        modelBuilder.Entity<Citoyen>().ToTable("Citoyens");
        modelBuilder.Entity<Inscription>().ToTable("Inscriptions");
        modelBuilder.Entity<Utilisateur>().ToTable("Utilisateurs");
        modelBuilder.Entity<LogAudit>().ToTable("LogsAudit");
        modelBuilder.Entity<SuggestionCitoyenne>().ToTable("SuggestionsCitoyennes");
        modelBuilder.Entity<Organisation>().ToTable("Organisations");
        modelBuilder.Entity<ParametreFonctionnalite>().ToTable("ParametresFonctionnalites");

        modelBuilder.Entity<ParametreFonctionnalite>()
            .HasIndex(p => p.Cle)
            .IsUnique();

        // SaaS : Index unique sur le slug d'organisation
        modelBuilder.Entity<Organisation>()
            .HasIndex(o => o.CodeSlug)
            .IsUnique();

        // Relation Activite -> Organisation (SaaS)
        modelBuilder.Entity<Activite>()
            .HasOne(a => a.Organisation)
            .WithMany(o => o.Activites)
            .HasForeignKey(a => a.OrganisationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // 2. Citoyen : Index unique sur le courriel
        modelBuilder.Entity<Citoyen>()
            .HasIndex(c => c.Courriel)
            .IsUnique();

        // 3. Inscription : Index composite ActiviteId + CitoyenId
        modelBuilder.Entity<Inscription>()
            .HasIndex(i => new { i.ActiviteId, i.CitoyenId });

        // Inscription : Index unique sur le jeton de réservation temporaire
        modelBuilder.Entity<Inscription>()
            .HasIndex(i => i.ReservationToken)
            .IsUnique();

        // Inscription : Index unique sur le jeton d'annulation citoyenne
        modelBuilder.Entity<Inscription>()
            .HasIndex(i => i.JetonAnnulation)
            .IsUnique();

        // Relations Inscription -> Activité
        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Activite)
            .WithMany(a => a.Inscriptions)
            .HasForeignKey(i => i.ActiviteId)
            .OnDelete(DeleteBehavior.Cascade);

        // Relations Inscription -> Citoyen
        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Citoyen)
            .WithMany(c => c.Inscriptions)
            .HasForeignKey(i => i.CitoyenId)
            .OnDelete(DeleteBehavior.Restrict);

        // 4. Utilisateur : Index unique sur l'identifiant
        modelBuilder.Entity<Utilisateur>()
            .HasIndex(u => u.Identifiant)
            .IsUnique();

        // 5. Logs Audit : Index chronologique pour les requêtes de traçabilité
        modelBuilder.Entity<LogAudit>()
            .HasIndex(l => l.DateAction);
    }
}