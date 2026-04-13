using Bibliotheque.Donnees.Data;
using Bibliotheque.Donnees.Interfaces;
using Bibliotheque.Modeles.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Donnees.Repositories;

// ─────────────────────────────────────────────────────────────────────────────
//  Chaque Repository hérite de RepositoryBase et implémente son interface.
//  Include() charge les données liées (navigation properties).
//  Example : .Include(l => l.Auteur) charge l'auteur du livre en une seule requête SQL.
// ─────────────────────────────────────────────────────────────────────────────

// ── LivreRepository ───────────────────────────────────────────────────────────
public class LivreRepository : RepositoryBase<Livre>, ILivreRepository
{
    public LivreRepository(BibliothequeContext contexte) : base(contexte) { }

    /// <summary>Retourne tous les livres avec leur auteur et leur catégorie.</summary>
    public List<Livre> ObtenirAvecAuteur()
    {
        return _contexte.Livres
                        .Include(l => l.Auteur)
                        .Include(l => l.Categorie)
                        .ToList();
    }

    /// <summary>Retourne les livres d'une catégorie, triés par titre.</summary>
    public List<Livre> ObtenirParCategorie(int categorieId)
    {
        return _contexte.Livres
                        .Include(l => l.Auteur)
                        .Where(l => l.CategorieId == categorieId)
                        .OrderBy(l => l.Titre)
                        .ToList();
    }

    /// <summary>Retourne les livres avec au moins un exemplaire disponible.</summary>
    public List<Livre> ObtenirDisponibles()
    {
        return _contexte.Livres
                        .Include(l => l.Auteur)
                        .Include(l => l.Categorie)
                        .Where(l => l.ExemplairesDisponibles > 0)
                        .OrderBy(l => l.Titre)
                        .ToList();
    }

    /// <summary>Recherche les livres dont le titre contient le mot-clé (insensible à la casse).</summary>
    public List<Livre> RechercherParTitre(string motCle)
    {
        string motCleMinuscule = motCle.ToLower();

        return _contexte.Livres
                        .Include(l => l.Auteur)
                        .Include(l => l.Categorie)
                        .Where(l => l.Titre.ToLower().Contains(motCleMinuscule))
                        .OrderBy(l => l.Titre)
                        .ToList();
    }

    /// <summary>Retourne tous les livres d'un auteur donné.</summary>
    public List<Livre> ObtenirParAuteur(int auteurId)
    {
        return _contexte.Livres
                        .Include(l => l.Categorie)
                        .Where(l => l.AuteurId == auteurId)
                        .OrderByDescending(l => l.AnneePublication)
                        .ToList();
    }

    /// <summary>Retourne le livre correspondant à l'ISBN, ou null si introuvable.</summary>
    public Livre? ObtenirParISBN(string isbn)
    {
        return _contexte.Livres
                        .Include(l => l.Auteur)
                        .FirstOrDefault(l => l.ISBN == isbn);
    }
}

// ── AuteurRepository ──────────────────────────────────────────────────────────
public class AuteurRepository : RepositoryBase<Auteur>, IAuteurRepository
{
    public AuteurRepository(BibliothequeContext contexte) : base(contexte) { }

    /// <summary>Retourne tous les auteurs avec leurs livres chargés.</summary>
    public List<Auteur> ObtenirAvecLivres()
    {
        return _contexte.Auteurs
                        .Include(a => a.Livres)
                        .ThenInclude(l => l.Categorie) // Charge aussi la catégorie de chaque livre
                        .OrderBy(a => a.Nom)
                        .ToList();
    }

    /// <summary>Recherche les auteurs par nom ou prénom.</summary>
    public List<Auteur> RechercherParNom(string motCle)
    {
        string motCleMinuscule = motCle.ToLower();

        return _contexte.Auteurs
                        .Where(a => a.Nom.ToLower().Contains(motCleMinuscule)
                                 || a.Prenom.ToLower().Contains(motCleMinuscule))
                        .OrderBy(a => a.Nom)
                        .ToList();
    }
}

// ── CategorieRepository ───────────────────────────────────────────────────────
public class CategorieRepository : RepositoryBase<Categorie>, ICategorieRepository
{
    public CategorieRepository(BibliothequeContext contexte) : base(contexte) { }

    /// <summary>Retourne la catégorie correspondant exactement au nom donné.</summary>
    public Categorie? ObtenirParNom(string nom)
    {
        return _contexte.Categories
                        .FirstOrDefault(c => c.Nom.ToLower() == nom.ToLower());
    }

    /// <summary>Retourne toutes les catégories avec leurs livres chargés.</summary>
    public List<Categorie> ObtenirAvecLivres()
    {
        return _contexte.Categories
                        .Include(c => c.Livres)
                        .ThenInclude(l => l.Auteur)
                        .OrderBy(c => c.Nom)
                        .ToList();
    }
}
