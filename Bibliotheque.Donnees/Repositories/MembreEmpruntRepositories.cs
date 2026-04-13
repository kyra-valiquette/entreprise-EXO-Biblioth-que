using Bibliotheque.Donnees.Data;
using Bibliotheque.Donnees.Interfaces;
using Bibliotheque.Modeles.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Donnees.Repositories;

// ── MembreRepository ──────────────────────────────────────────────────────────
public class MembreRepository : RepositoryBase<Membre>, IMembreRepository
{
    public MembreRepository(BibliothequeContext contexte) : base(contexte) { }

    /// <summary>Retourne le membre correspondant à l'adresse e-mail, ou null.</summary>
    public Membre? ObtenirParEmail(string email)
    {
        return _contexte.Membres
                        .FirstOrDefault(m => m.Email.ToLower() == email.ToLower());
    }

    /// <summary>Retourne tous les membres avec leurs emprunts (et les livres empruntés).</summary>
    public List<Membre> ObtenirAvecEmprunts()
    {
        return _contexte.Membres
                        .Include(m => m.Emprunts)
                        .ThenInclude(e => e.Livre)
                        .OrderBy(m => m.Nom)
                        .ToList();
    }

    /// <summary>Retourne les membres d'un type précis (Standard, Etudiant, etc.).</summary>
    public List<Membre> ObtenirParType(TypeMembre type)
    {
        return _contexte.Membres
                        .Where(m => m.Type == type)
                        .OrderBy(m => m.Nom)
                        .ToList();
    }
}

// ── EmpruntRepository ─────────────────────────────────────────────────────────
public class EmpruntRepository : RepositoryBase<Emprunt>, IEmpruntRepository
{
    public EmpruntRepository(BibliothequeContext contexte) : base(contexte) { }

    /// <summary>Retourne tous les emprunts d'un membre, du plus récent au plus ancien.</summary>
    public List<Emprunt> ObtenirParMembre(int membreId)
    {
        return _contexte.Emprunts
                        .Include(e => e.Livre)
                        .ThenInclude(l => l!.Auteur)
                        .Where(e => e.MembreId == membreId)
                        .OrderByDescending(e => e.DateEmprunt)
                        .ToList();
    }

    /// <summary>Retourne les emprunts avec le statut EnCours.</summary>
    public List<Emprunt> ObtenirEnCours()
    {
        return _contexte.Emprunts
                        .Include(e => e.Membre)
                        .Include(e => e.Livre)
                        .Where(e => e.Statut == StatutEmprunt.EnCours)
                        .OrderBy(e => e.DateRetourPrevue) // Les retours les plus urgents en premier
                        .ToList();
    }

    /// <summary>Retourne les emprunts EnCours dont la date de retour est dépassée.</summary>
    public List<Emprunt> ObtenirEnRetard()
    {
        DateTime maintenant = DateTime.Now;

        return _contexte.Emprunts
                        .Include(e => e.Membre)
                        .Include(e => e.Livre)
                        .Where(e => e.Statut == StatutEmprunt.EnCours
                                 && e.DateRetourPrevue < maintenant)
                        .OrderBy(e => e.DateRetourPrevue)
                        .ToList();
    }

    /// <summary>Retourne tous les emprunts avec le membre et le livre chargés.</summary>
    public List<Emprunt> ObtenirAvecDetails()
    {
        return _contexte.Emprunts
                        .Include(e => e.Membre)
                        .Include(e => e.Livre)
                        .ThenInclude(l => l!.Auteur)
                        .OrderByDescending(e => e.DateEmprunt)
                        .ToList();
    }

    /// <summary>Compte le nombre d'emprunts actifs pour un membre.</summary>
    public int CompterEmpruntsActifsMembre(int membreId)
    {
        return _contexte.Emprunts
                        .Count(e => e.MembreId == membreId
                                 && e.Statut == StatutEmprunt.EnCours);
    }
}
