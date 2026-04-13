using Bibliotheque.Donnees.Data;
using Bibliotheque.Modeles.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotheque.Console.Exercices;

/// <summary>
/// ════════════════════════════════════════════════════════════════════
///  EXERCICES LINQ — À COMPLÉTER PAR LES ÉTUDIANTS
///  420-413 Développement d'applications pour entreprises
/// ════════════════════════════════════════════════════════════════════
///
///  Instructions :
///    - Chaque méthode contient un TODO à compléter
///    - Ne modifier que le code entre // TODO et le return
///    - Lancer ExercicesRunner.ExecuterTous() depuis Program.cs
///      pour voir les résultats affichés dans la console
///
///  Opérateurs LINQ exercés :
///    Where, OrderBy, ThenBy, Select, GroupBy,
///    Join, Union, Except, Take, Skip,
///    Sum, Average, Min, Max, Count, FirstOrDefault, Any, All
/// ════════════════════════════════════════════════════════════════════
/// </summary>
public class ExercicesLinq
{
    private readonly BibliothequeContext _contexte;

    public ExercicesLinq(BibliothequeContext contexte)
    {
        _contexte = contexte;
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 1 — Where + OrderBy + ThenBy
    //
    // Retourner tous les livres publiés APRÈS l'année donnée,
    // triés par année de publication croissante,
    // puis par titre alphabétique si même année.
    //
    // Exemple d'appel : Ex01_LivresApresAnnee(1950)
    // ──────────────────────────────────────────────────────────────────
    public List<Livre> Ex01_LivresApresAnnee(int annee)
    {
        List<Livre> livres = _contexte.Livres
                                      .Include(l => l.Auteur)
                                      .Include(l => l.Categorie)
                                      .ToList();

        // TODO : filtrer les livres publiés APRÈS `annee` (strictement supérieur),
        //        trier par AnneePublication croissant, puis par Titre alphabétique.

        return new List<Livre>(); // ← remplacer cette ligne par votre code
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 2 — Where + OrderByDescending
    //
    // Retourner les membres inscrits depuis moins de 6 mois,
    // triés du plus récent au plus ancien.
    // ──────────────────────────────────────────────────────────────────
    public List<Membre> Ex02_MembresRecents()
    {
        List<Membre> membres = _contexte.Membres.ToList();
        DateTime dateMinimum = DateTime.Now.AddMonths(-6);

        // TODO : filtrer les membres dont la DateInscription est après dateMinimum,
        //        trier par DateInscription décroissante (les plus récents en premier).

        return new List<Membre>(); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 3 — Sum (agrégation)
    //
    // Calculer la valeur totale du catalogue :
    // somme de (Prix × NombreExemplaires) pour chaque livre.
    // ──────────────────────────────────────────────────────────────────
    public decimal Ex03_ValeurTotaleCatalogue()
    {
        List<Livre> livres = _contexte.Livres.ToList();

        // TODO : calculer la somme de (Prix * NombreExemplaires) pour tous les livres.
        // Astuce : utilisez .Sum(l => ...)

        return 0m; // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 4 —
    //
    // Trouver l'auteur ayant écrit le plus grand nombre de livres.
    // Retourner un tuple (Auteur, NombreLivres).
    // ──────────────────────────────────────────────────────────────────
    public (Auteur? Auteur, int NombreLivres) Ex04_AuteurLePlusProductif()
    {
        List<Livre> livres = _contexte.Livres
                                      .Include(l => l.Auteur)
                                      .ToList();

        // TODO :
        // 1. Grouper les livres par Auteur (l.Auteur!)
        // 2. Pour chaque groupe, calculer le nombre de livres
        // 3. Trier par nombre de livres décroissant
        // 4. Prendre le premier résultat avec FirstOrDefault()

        return (null, 0); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 5 — GroupBy + Average
    //
    // Calculer la moyenne du nombre d'emprunts par membre,
    // en ne considérant que les membres ayant au moins 1 emprunt.
    // ──────────────────────────────────────────────────────────────────
    public double Ex05_MoyenneEmpruntsParMembre()
    {
        List<Emprunt> emprunts = _contexte.Emprunts.ToList();

        // TODO :
        // 1. Grouper les emprunts par MembreId
        // 2. Pour chaque groupe, compter le nombre d'emprunts
        // 3. Calculer la moyenne de ces comptes avec .Average()

        return 0.0; // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 6 — Union
    //
    // Retourner les livres DISPONIBLES appartenant à la catégorie
    // "Roman" OU à la catégorie "Science-Fiction".
    // Utiliser .Union() pour fusionner deux listes sans doublons.
    // ──────────────────────────────────────────────────────────────────
    public List<Livre> Ex06_LivresRomanOuScienceFiction()
    {
        List<Livre> livresDisponibles = _contexte.Livres
                                                 .Include(l => l.Auteur)
                                                 .Include(l => l.Categorie)
                                                 .Where(l => l.ExemplairesDisponibles > 0)
                                                 .ToList();

        // TODO :
        // 1. Créer une liste romans = livres dont Categorie.Nom == "Roman"
        // 2. Créer une liste sf     = livres dont Categorie.Nom == "Science-Fiction"
        // 3. Fusionner avec .Union() et trier par Titre

        return new List<Livre>(); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 7 — Join
    //
    // Retourner les noms complets des membres qui ont emprunté
    // (ou ont déjà emprunté) un livre dont le titre contient
    // le mot-clé donné.
    // Résultat : liste de strings distinctes (NomComplet du membre).
    // ──────────────────────────────────────────────────────────────────
    public List<string> Ex07_MembresAyantEmprunte(string motCleTitre)
    {
        List<Membre>  membres  = _contexte.Membres.ToList();
        List<Livre>   livres   = _contexte.Livres.ToList();
        List<Emprunt> emprunts = _contexte.Emprunts.ToList();

        // TODO :
        // 1. Trouver les IDs des livres dont le titre contient motCleTitre (ToLower)
        // 2. Filtrer les emprunts dont le LivreId est dans cette liste d'IDs
        // 3. Joindre avec les membres sur MembreId == m.Id
        // 4. Retourner les NomComplet distincts et triés

        return new List<string>(); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 8 — Except
    //
    // Retourner les noms des catégories qui n'ont eu
    // AUCUN emprunt (dont aucun livre n'a jamais été emprunté).
    // ──────────────────────────────────────────────────────────────────
    public List<string> Ex08_CategoriesSansEmprunt()
    {
        List<Categorie> categories = _contexte.Categories.ToList();
        List<Livre>     livres     = _contexte.Livres.ToList();
        List<Emprunt>   emprunts   = _contexte.Emprunts.ToList();

        // TODO :
        // 1. Trouver les IDs de livres qui ont au moins un emprunt
        // 2. Trouver les IDs de catégories de ces livres empruntés
        // 3. Trouver les IDs de toutes les catégories
        // 4. Utiliser .Except() ou .Where() pour trouver celles sans emprunt
        // 5. Retourner les noms triés alphabétiquement

        return new List<string>(); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 9 — Skip + Take (pagination)
    //
    // Implémenter une pagination sur les livres triés par titre.
    // pageNumero commence à 1.
    // taillePage = nombre de livres par page.
    //
    // Exemple : pageNumero=2, taillePage=5 → retourne les livres 6 à 10.
    // ──────────────────────────────────────────────────────────────────
    public List<Livre> Ex09_LivresPagines(int pageNumero, int taillePage = 5)
    {
        List<Livre> livresTries = _contexte.Livres
                                           .Include(l => l.Auteur)
                                           .OrderBy(l => l.Titre)
                                           .ToList();

        // TODO : utiliser .Skip() et .Take() pour retourner la bonne page.
        // Rappel : Skip((pageNumero - 1) * taillePage) permet de sauter les pages précédentes.

        return new List<Livre>(); // ← remplacer cette ligne
    }

    // ──────────────────────────────────────────────────────────────────
    // EXERCICE 10 — Requête complète
    //
    // Créer un rapport des membres qui ont des pénalités de retard.
    // Pour chaque membre concerné, retourner :
    //   - NomMembre     : nom complet du membre
    //   - NombreRetards : nombre d'emprunts en retard
    //   - PenaliteTotale : 0,25 $ × jours de retard (total pour ce membre)
    // Trier par pénalité totale décroissante.
    // ──────────────────────────────────────────────────────────────────
    public List<RapportPenalite> Ex10_RapportPenalites()
    {
        List<Membre>  membres  = _contexte.Membres.ToList();
        List<Emprunt> emprunts = _contexte.Emprunts.ToList();
        DateTime maintenant    = DateTime.Now;

        // TODO :
        // 1. Filtrer les emprunts EnCours dont DateRetourPrevue < maintenant (= en retard)
        // 2. Grouper par MembreId
        // 3. Pour chaque groupe, calculer :
        //      NombreRetards  = nombre d'emprunts dans le groupe
        //      PenaliteTotale = somme de ((maintenant - e.DateRetourPrevue).TotalDays * 0.25m)
        // 4. Joindre avec les membres pour obtenir le NomComplet
        // 5. Créer un objet RapportPenalite pour chaque résultat
        // 6. Trier par PenaliteTotale décroissante

        return new List<RapportPenalite>(); // ← remplacer cette ligne
    }
}

// ─────────────────────────────────────────────────────────────────────────────
//  DTO utilisé pour le résultat de l'exercice 10
// ─────────────────────────────────────────────────────────────────────────────
public class RapportPenalite
{
    public string  NomMembre      { get; set; } = string.Empty;
    public int     NombreRetards  { get; set; }
    public decimal PenaliteTotale { get; set; }
}
