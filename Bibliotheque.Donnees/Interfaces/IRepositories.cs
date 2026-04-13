using Bibliotheque.Modeles.Models;

namespace Bibliotheque.Donnees.Interfaces;

// ─────────────────────────────────────────────────────────────────────────────
//  Concepts POO illustrés :
//    - Interface  : contrat que toute classe doit respecter
//    - Générique  : IRepository<T> fonctionne pour n'importe quel type T
//    - Héritage d'interface : ILivreRepository hérite de IRepository<Livre>
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Interface générique de base.
/// Le "where T : class" signifie que T doit être une classe (pas un int, bool, etc.).
/// </summary>
public interface IRepository<T> where T : class
{
    T?       ObtenirParId(int id);
    List<T>  ObtenirTout();
    void     Ajouter(T entite);
    void     Modifier(T entite);
    void     Supprimer(int id);
    int      Compter();
}

// ── Interfaces spécifiques ────────────────────────────────────────────────────
// Ces interfaces héritent de IRepository et ajoutent des méthodes propres
// à chaque type d'entité.

public interface ILivreRepository : IRepository<Livre>
{
    List<Livre> ObtenirAvecAuteur();
    List<Livre> ObtenirParCategorie(int categorieId);
    List<Livre> ObtenirDisponibles();
    List<Livre> RechercherParTitre(string motCle);
    List<Livre> ObtenirParAuteur(int auteurId);
    Livre?      ObtenirParISBN(string isbn);
}

public interface IMembreRepository : IRepository<Membre>
{
    Membre?      ObtenirParEmail(string email);
    List<Membre> ObtenirAvecEmprunts();
    List<Membre> ObtenirParType(TypeMembre type);
}

public interface IAuteurRepository : IRepository<Auteur>
{
    List<Auteur> ObtenirAvecLivres();
    List<Auteur> RechercherParNom(string motCle);
}

public interface ICategorieRepository : IRepository<Categorie>
{
    Categorie?       ObtenirParNom(string nom);
    List<Categorie>  ObtenirAvecLivres();
}

public interface IEmpruntRepository : IRepository<Emprunt>
{
    List<Emprunt> ObtenirParMembre(int membreId);
    List<Emprunt> ObtenirEnCours();
    List<Emprunt> ObtenirEnRetard();
    List<Emprunt> ObtenirAvecDetails();
    int           CompterEmpruntsActifsMembre(int membreId);
}
