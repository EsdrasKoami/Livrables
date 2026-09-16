using Microsoft.EntityFrameworkCore;
using EngagementCitoyen.Backend.Entities;

namespace EngagementCitoyen.Backend.Data;

public class AppDbContext : DbContext
{
    // Constructeur
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSets pour les entités ,  Creations des tables dans la base de données
    public DbSet<Activite> Activites => Set<Activite>();
    public DbSet<Citoyen> Citoyens => Set<Citoyen>();
    public DbSet<Inscription> Inscriptions => Set<Inscription>();

    // Configuration des relations et contraintes

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Index unique pour éviter les doublons Citoyen (par courriel)
        modelBuilder.Entity<Citoyen>()
            .HasIndex(c => c.Courriel)
            .IsUnique();

        // Index composite : 1 inscription max par citoyen sur une même activité
        modelBuilder.Entity<Inscription>()
            .HasIndex(i => new { i.ActiviteId, i.CitoyenId });

        // Index unique pour la recherche rapide par jeton de réservation
        modelBuilder.Entity<Inscription>()
            .HasIndex(i => i.ReservationToken)
            .IsUnique();

        // Relations
        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Activite)
            .WithMany(a => a.Inscriptions)
            .HasForeignKey(i => i.ActiviteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Inscription>()
            .HasOne(i => i.Citoyen)
            .WithMany(c => c.Inscriptions)
            .HasForeignKey(i => i.CitoyenId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}