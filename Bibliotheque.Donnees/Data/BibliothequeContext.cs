using Bibliotheque.Modeles.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Donnees.Data;

/// <summary>
/// Contexte EF Core : point d'entrée vers la base de données.
/// Chaque DbSet représente une table dans la BD.
///
/// Concepts EF Core illustrés :
///   - DbSet<T>    : collection d'entités mappée à une table
///   - Fluent API  : configuration des relations et contraintes dans OnModelCreating
///   - Relations   : HasOne / WithMany pour définir les associations 1-N
/// </summary>
public class BibliothequeContext : DbContext
{
    // Chaque propriété correspond à une table dans la base de données SQLite
    public DbSet<Membre>    Membres    { get; set; }
    public DbSet<Auteur>    Auteurs    { get; set; }
    public DbSet<Livre>     Livres     { get; set; }
    public DbSet<Categorie> Categories { get; set; }
    public DbSet<Emprunt>   Emprunts   { get; set; }

    public BibliothequeContext(DbContextOptions<BibliothequeContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Configuration de la table Membres ──────────────────────────
        modelBuilder.Entity<Membre>(entite =>
        {
            entite.ToTable("Membres");
            entite.HasKey(m => m.Id);
            entite.Property(m => m.Nom).IsRequired().HasMaxLength(100);
            entite.Property(m => m.Prenom).IsRequired().HasMaxLength(100);
            entite.Property(m => m.Email).IsRequired().HasMaxLength(200);
            entite.Property(m => m.NumeroMembre).HasMaxLength(30);
            // Index unique : deux membres ne peuvent pas avoir le même email
            entite.HasIndex(m => m.Email).IsUnique();
            entite.HasIndex(m => m.NumeroMembre).IsUnique();
        });

        // ── Configuration de la table Auteurs ──────────────────────────
        modelBuilder.Entity<Auteur>(entite =>
        {
            entite.ToTable("Auteurs");
            entite.HasKey(a => a.Id);
            entite.Property(a => a.Nom).IsRequired().HasMaxLength(100);
            entite.Property(a => a.Prenom).IsRequired().HasMaxLength(100);
        });

        // ── Configuration de la table Categories ───────────────────────
        modelBuilder.Entity<Categorie>(entite =>
        {
            entite.ToTable("Categories");
            entite.HasKey(c => c.Id);
            entite.Property(c => c.Nom).IsRequired().HasMaxLength(100);
            entite.HasIndex(c => c.Nom).IsUnique();
        });

        // ── Configuration de la table Livres ───────────────────────────
        modelBuilder.Entity<Livre>(entite =>
        {
            entite.ToTable("Livres");
            entite.HasKey(l => l.Id);
            entite.Property(l => l.Titre).IsRequired().HasMaxLength(300);
            entite.Property(l => l.ISBN).IsRequired().HasMaxLength(20);
            entite.Property(l => l.Prix).HasPrecision(10, 2);
            entite.HasIndex(l => l.ISBN).IsUnique();

            // Relation Livre → Auteur : un livre a UN auteur,
            // un auteur peut avoir PLUSIEURS livres
            entite.HasOne(l => l.Auteur)
                  .WithMany(a => a.Livres)
                  .HasForeignKey(l => l.AuteurId)
                  .OnDelete(DeleteBehavior.Restrict); // Interdit de supprimer un auteur qui a des livres

            // Relation Livre → Categorie
            entite.HasOne(l => l.Categorie)
                  .WithMany(c => c.Livres)
                  .HasForeignKey(l => l.CategorieId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Configuration de la table Emprunts ─────────────────────────
        modelBuilder.Entity<Emprunt>(entite =>
        {
            entite.ToTable("Emprunts");
            entite.HasKey(e => e.Id);

            // Relation Emprunt → Membre
            entite.HasOne(e => e.Membre)
                  .WithMany(m => m.Emprunts)
                  .HasForeignKey(e => e.MembreId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Relation Emprunt → Livre
            entite.HasOne(e => e.Livre)
                  .WithMany(l => l.Emprunts)
                  .HasForeignKey(e => e.LivreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
