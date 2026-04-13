namespace Bibliotheque.Modeles.Models;

// ─────────────────────────────────────────────────────────────────────────────
//  Ce fichier contient trois modèles liés entre eux :
//    Auteur  (1) ──► (*) Livre
//    Categorie (1) ──► (*) Livre
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente l'auteur d'un livre.
/// Un auteur peut avoir écrit plusieurs livres (relation 1-N).
/// </summary>
public class Auteur
{
    public int    Id             { get; set; }
    public string Nom            { get; set; } = string.Empty;
    public string Prenom         { get; set; } = string.Empty;
    public string? Nationalite   { get; set; }
    public int?   AnneeNaissance { get; set; }

    // Collection de navigation : liste des livres de cet auteur
    public List<Livre> Livres { get; set; } = new();

    // Propriété calculée (lecture seule)
    public string NomComplet => $"{Prenom} {Nom}";

    public Auteur() { }

    public Auteur(string nom, string prenom, string? nationalite = null, int? anneeNaissance = null)
    {
        Nom            = nom;
        Prenom         = prenom;
        Nationalite    = nationalite;
        AnneeNaissance = anneeNaissance;
    }

    public override string ToString() => NomComplet;
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente une catégorie de livres (Roman, Science-Fiction, etc.).
/// </summary>
public class Categorie
{
    public int    Id          { get; set; }
    public string Nom         { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Collection de navigation : tous les livres de cette catégorie
    public List<Livre> Livres { get; set; } = new();

    //public Categorie() { }

    public Categorie(string nom, string? description = null)
    {
        Nom         = nom;
        Description = description;
    }

    public override string ToString() => Nom;
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente un livre disponible dans la bibliothèque.
/// Un livre appartient à un auteur et à une catégorie.
/// </summary>
public class Livre
{
    public int     Id                    { get; set; }
    public string  Titre                 { get; set; } = string.Empty;
    public string  ISBN                  { get; set; } = string.Empty;
    public int     AnneePublication      { get; set; }
    public string? Editeur               { get; set; }
    public int     NombrePages           { get; set; }
    public decimal Prix                  { get; set; }
    public int     NombreExemplaires     { get; set; }
    public int     ExemplairesDisponibles { get; set; }

    // Clé étrangère vers Auteur
    public int    AuteurId { get; set; }
    public Auteur? Auteur  { get; set; }

    // Clé étrangère vers Categorie
    public int       CategorieId { get; set; }
    public Categorie? Categorie  { get; set; }

    // Collection de navigation : tous les emprunts de ce livre
    public List<Emprunt> Emprunts { get; set; } = new();

    // Propriété calculée : true si au moins un exemplaire est disponible
    public bool EstDisponible => ExemplairesDisponibles > 0;

    public Livre() { }

    public Livre(string titre, string isbn, int anneePublication,
                 int auteurId, int categorieId,
                 decimal prix = 0, int nombreExemplaires = 1)
    {
        Titre                  = titre;
        ISBN                   = isbn;
        AnneePublication       = anneePublication;
        AuteurId               = auteurId;
        CategorieId            = categorieId;
        Prix                   = prix;
        NombreExemplaires      = nombreExemplaires;
        ExemplairesDisponibles = nombreExemplaires;
    }

    public override string ToString()
        => $"\"{Titre}\" — {Auteur?.NomComplet ?? "Auteur inconnu"} ({AnneePublication})";
}
