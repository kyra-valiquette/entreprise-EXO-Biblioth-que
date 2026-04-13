namespace Bibliotheque.Modeles.Models;

// ─────────────────────────────────────────────────────────────────────────────
//  Concepts illustrés :
//    - Encapsulation : propriétés calculées (lecture seule)
//    - Méthode métier : Retourner() encapsule la logique de retour
//    - Enum : StatutEmprunt décrit l'état de l'emprunt
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente l'emprunt d'un livre par un membre.
/// </summary>
public class Emprunt
{
    public int  Id       { get; set; }

    // Clé étrangère vers Membre
    public int    MembreId { get; set; }
    public Membre? Membre  { get; set; }

    // Clé étrangère vers Livre
    public int   LivreId { get; set; }
    public Livre? Livre  { get; set; }

    public DateTime  DateEmprunt           { get; set; }
    public DateTime  DateRetourPrevue      { get; set; }
    public DateTime? DateRetourEffective   { get; set; }

    public StatutEmprunt Statut { get; set; }

    // ── Propriétés calculées (lecture seule) ──────────────────────────

    /// <summary>True si l'emprunt est actif ET que la date de retour est dépassée.</summary>
    public bool EstEnRetard
        => Statut == StatutEmprunt.EnCours && DateTime.Now > DateRetourPrevue;

    /// <summary>Nombre de jours de retard (0 si pas en retard).</summary>
    public int JoursDeRetard
        => EstEnRetard ? (int)(DateTime.Now - DateRetourPrevue).TotalDays : 0;

    /// <summary>Pénalité calculée : 0,25 $ par jour de retard.</summary>
    public decimal PenaliteRetard => JoursDeRetard * 0.25m;

    /// <summary>True si le livre a été retourné.</summary>
    public bool EstRetourne => Statut == StatutEmprunt.Retourne;

    // ── Constructeurs ─────────────────────────────────────────────────

    // Constructeur vide requis par EF Core
    public Emprunt() { }

    public Emprunt(int membreId, int livreId, int dureeJours = 14)
    {
        MembreId         = membreId;
        LivreId          = livreId;
        DateEmprunt      = DateTime.Now;
        DateRetourPrevue = DateTime.Now.AddDays(dureeJours);
        Statut           = StatutEmprunt.EnCours;
    }

    // ── Méthode métier ────────────────────────────────────────────────

    /// <summary>
    /// Enregistre le retour du livre.
    /// Cette méthode centralise la logique : on ne peut pas oublier de
    /// mettre à jour le statut et la date en même temps.
    /// </summary>
    public void Retourner()
    {
        DateRetourEffective = DateTime.Now;
        Statut              = StatutEmprunt.Retourne;
    }

    public override string ToString()
        => $"Emprunt #{Id} — {Livre?.Titre ?? "?"} " +
           $"par {Membre?.NomComplet ?? "?"} " +
           $"({Statut}, retour prévu le {DateRetourPrevue:dd/MM/yyyy})";
}

/// <summary>
/// Décrit les états possibles d'un emprunt.
/// </summary>
public enum StatutEmprunt
{
    EnCours,
    Retourne,
    EnRetard   // Utilisé pour des filtres manuels dans les rapports
}
