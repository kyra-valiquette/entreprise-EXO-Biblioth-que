using Bibliotheque.Donnees.Data;
using Bibliotheque.Donnees.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Donnees.Repositories;

/// <summary>
/// Classe générique qui implémente les opérations CRUD de base.
/// Toutes les classes Repository héritent de celle-ci pour éviter la répétition.
///
/// Concepts POO illustrés :
///   - Classe abstraite générique : RepositoryBase<T>
///   - Héritage                   : LivreRepository : RepositoryBase<Livre>
///   - Interface générique        : implémente IRepository<T>
///   - virtual / override         : les sous-classes peuvent redéfinir les méthodes
/// </summary>
public abstract class RepositoryBase<T> : IRepository<T> where T : class
{
    // Protégé : accessible dans cette classe et les sous-classes
    protected readonly BibliothequeContext _contexte;
    protected readonly DbSet<T>           _dbSet;

    protected RepositoryBase(BibliothequeContext contexte)
    {
        _contexte = contexte;
        _dbSet    = contexte.Set<T>(); // Retourne le DbSet correspondant au type T
    }

    // virtual = la sous-classe PEUT redéfinir cette méthode si besoin
    public virtual T? ObtenirParId(int id)
        => _dbSet.Find(id);

    public virtual List<T> ObtenirTout()
        => _dbSet.ToList();

    public virtual void Ajouter(T entite)
    {
        _dbSet.Add(entite);
        _contexte.SaveChanges(); // Envoie le INSERT à la base de données
    }

    public virtual void Modifier(T entite)
    {
        _dbSet.Update(entite);
        _contexte.SaveChanges(); // Envoie le UPDATE à la base de données
    }

    public virtual void Supprimer(int id)
    {
        T? entite = ObtenirParId(id);
        if (entite != null)
        {
            _dbSet.Remove(entite);
            _contexte.SaveChanges(); // Envoie le DELETE à la base de données
        }
    }

    public virtual int Compter()
        => _dbSet.Count();
}
