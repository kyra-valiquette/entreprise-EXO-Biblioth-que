using Bibliotheque.Donnees.Interfaces;
using Bibliotheque.Modeles.Models;

namespace Bibliotheque.Services;

/// <summary>
/// Service principal : contient la logique métier de la bibliothèque.
/// Il utilise les repositories (injection de dépendances) pour accéder aux données.
///
/// Concepts illustrés :
///   - Injection de dépendances (manuelle) : les repositories sont passés en paramètre
///   - Séparation des responsabilités : le service ne sait pas comment les données
///     sont stockées, il délègue cette responsabilité aux repositories
///   - LINQ : requêtes lisibles pas à pas
/// </summary>
public class BibliothequeService
{
    // Repositories injectés via le constructeur
    private readonly ILivreRepository    _livreRepo;
    private readonly IMembreRepository   _membreRepo;
    private readonly IEmpruntRepository  _empruntRepo;
    private readonly IAuteurRepository   _auteurRepo;
    private readonly ICategorieRepository _categorieRepo;

    public BibliothequeService(
        ILivreRepository    livreRepo,
        IMembreRepository   membreRepo,
        IEmpruntRepository  empruntRepo,
        IAuteurRepository   auteurRepo,
        ICategorieRepository categorieRepo)
    {
        _livreRepo     = livreRepo;
        _membreRepo    = membreRepo;
        _empruntRepo   = empruntRepo;
        _auteurRepo    = auteurRepo;
        _categorieRepo = categorieRepo;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  OPÉRATIONS MÉTIER
    // ═══════════════════════════════════════════════════════════════════

    /// <summary>
    /// Tente de créer un emprunt pour un membre et un livre.
    /// Retourne un tuple (bool Succes, string Message) pour indiquer le résultat.
    /// </summary>
    public (bool Succes, string Message) EmprunterLivre(int membreId, int livreId)
    {
        // 1. Vérifier que le membre existe
        Membre? membre = _membreRepo.ObtenirParId(membreId);
        if (membre == null)
            return (false, "Membre introuvable.");

        // 2. Vérifier que le livre existe
        Livre? livre = _livreRepo.ObtenirParId(livreId);
        if (livre == null)
            return (false, "Livre introuvable.");

        // 3. Vérifier la disponibilité
        if (!livre.EstDisponible)
            return (false, $"Aucun exemplaire disponible pour \"{livre.Titre}\".");

        // 4. Vérifier la limite d'emprunts du membre
        int nombreEmpruntsActifs = _empruntRepo.CompterEmpruntsActifsMembre(membreId);
        if (!membre.PeutEmprunter(nombreEmpruntsActifs))
        {
            return (false,
                $"{membre.NomComplet} a atteint sa limite de {membre.NombreEmpruntsMaximum} emprunts.");
        }

        // 5. Créer l'emprunt (14 jours par défaut)
        Emprunt emprunt = new Emprunt(membreId, livreId);
        _empruntRepo.Ajouter(emprunt);

        // 6. Mettre à jour le nombre d'exemplaires disponibles
        livre.ExemplairesDisponibles--;
        _livreRepo.Modifier(livre);

        return (true, $"Emprunt créé. Retour prévu le {emprunt.DateRetourPrevue:dd/MM/yyyy}.");
    }

    /// <summary>
    /// Enregistre le retour d'un livre emprunté.
    /// </summary>
    public (bool Succes, string Message) RetournerLivre(int empruntId)
    {
        Emprunt? emprunt = _empruntRepo.ObtenirParId(empruntId);
        if (emprunt == null)
            return (false, "Emprunt introuvable.");

        if (emprunt.EstRetourne)
            return (false, "Ce livre a déjà été retourné.");

        // La méthode Retourner() de l'emprunt met à jour le statut et la date
        emprunt.Retourner();
        _empruntRepo.Modifier(emprunt);

        // Remettre l'exemplaire en disponibilité
        Livre? livre = _livreRepo.ObtenirParId(emprunt.LivreId);
        if (livre != null)
        {
            livre.ExemplairesDisponibles++;
            _livreRepo.Modifier(livre);
        }

        // Message différent selon s'il y a une pénalité ou non
        if (emprunt.PenaliteRetard > 0)
        {
            return (true,
                $"Livre retourné avec {emprunt.JoursDeRetard} jour(s) de retard. " +
                $"Pénalité : {emprunt.PenaliteRetard:C}.");
        }
        else
        {
            return (true, "Livre retourné à temps. Merci !");
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  RAPPORTS LINQ
    //  Chaque méthode récupère d'abord les données, puis applique LINQ
    //  étape par étape pour faciliter la lecture.
    // ═══════════════════════════════════════════════════════════════════

    /// <summary>Retourne les N livres les plus empruntés de toute l'histoire.</summary>
    public List<(Livre Livre, int NombreEmprunts)> ObtenirLivresLesPlusEmpruntes(int top = 5)
    {
        List<Emprunt> tousLesEmprunts = _empruntRepo.ObtenirAvecDetails();

        // Grouper les emprunts par livre, compter, trier et prendre les N premiers
        var resultats = tousLesEmprunts
            .GroupBy(e => e.Livre!)
            .Select(groupe => (Livre: groupe.Key, NombreEmprunts: groupe.Count()))
            .OrderByDescending(x => x.NombreEmprunts)
            .Take(top)
            .ToList();

        return resultats;
    }

    /// <summary>Retourne les membres avec le plus d'emprunts actifs en ce moment.</summary>
    public List<(Membre Membre, int EmpruntsActifs)> ObtenirMembresLesPlusActifs(int top = 5)
    {
        List<Emprunt> empruntsActifs = _empruntRepo.ObtenirEnCours();

        var resultats = empruntsActifs
            .GroupBy(e => e.Membre!)
            .Select(groupe => (Membre: groupe.Key, EmpruntsActifs: groupe.Count()))
            .OrderByDescending(x => x.EmpruntsActifs)
            .Take(top)
            .ToList();

        return resultats;
    }

    /// <summary>Retourne des statistiques par catégorie.</summary>
    public List<StatistiqueCategorie> ObtenirStatistiquesParCategorie()
    {
        List<Livre>   tousLesLivres   = _livreRepo.ObtenirAvecAuteur();
        List<Emprunt> tousLesEmprunts = _empruntRepo.ObtenirAvecDetails();

        List<StatistiqueCategorie> stats = new List<StatistiqueCategorie>();

        // Grouper les livres par catégorie
        var groupesParCategorie = tousLesLivres.GroupBy(l => l.Categorie!);

        foreach (var groupe in groupesParCategorie)
        {
            Categorie categorie   = groupe.Key;
            List<Livre> livresCat = groupe.ToList();

            // Trouver les IDs des livres de cette catégorie
            List<int> idsDeLivres = livresCat.Select(l => l.Id).ToList();

            // Compter les emprunts qui concernent ces livres
            int nombreEmprunts = tousLesEmprunts
                .Count(e => idsDeLivres.Contains(e.LivreId));

            StatistiqueCategorie stat = new StatistiqueCategorie
            {
                NomCategorie      = categorie.Nom,
                NombreLivres      = livresCat.Count,
                ExemplairesTotaux = livresCat.Sum(l => l.NombreExemplaires),
                ExemplairesDispos = livresCat.Sum(l => l.ExemplairesDisponibles),
                NombreEmprunts    = nombreEmprunts,
                PrixMoyen         = livresCat.Average(l => l.Prix)
            };

            stats.Add(stat);
        }

        // Trier par nombre d'emprunts décroissant
        stats = stats.OrderByDescending(s => s.NombreEmprunts).ToList();

        return stats;
    }

    /// <summary>Retourne le rapport des emprunts en retard avec pénalités.</summary>
    public List<RapportRetard> ObtenirRapportRetards()
    {
        List<Emprunt> empruntsEnRetard = _empruntRepo.ObtenirEnRetard();
        DateTime maintenant = DateTime.Now;

        List<RapportRetard> rapport = new List<RapportRetard>();

        foreach (Emprunt emprunt in empruntsEnRetard)
        {
            int joursDeRetard = (int)(maintenant - emprunt.DateRetourPrevue).TotalDays;

            RapportRetard ligne = new RapportRetard
            {
                NomMembre       = emprunt.Membre!.NomComplet,
                TitreLivre      = emprunt.Livre!.Titre,
                DateRetourPrevu = emprunt.DateRetourPrevue,
                JoursDeRetard   = joursDeRetard,
                Penalite        = joursDeRetard * 0.25m
            };

            rapport.Add(ligne);
        }

        // Trier du plus en retard au moins en retard
        rapport = rapport.OrderByDescending(r => r.JoursDeRetard).ToList();

        return rapport;
    }

    /// <summary>Retourne les livres qui n'ont jamais été empruntés.</summary>
    public List<Livre> ObtenirLivresJamaisEmpruntes()
    {
        List<Livre>   tousLesLivres   = _livreRepo.ObtenirAvecAuteur();
        List<Emprunt> tousLesEmprunts = _empruntRepo.ObtenirAvecDetails();

        // Construire l'ensemble des IDs de livres qui ont été empruntés
        HashSet<int> idsLivresEmpruntes = tousLesEmprunts
            .Select(e => e.LivreId)
            .ToHashSet();

        // Garder seulement les livres absents de cet ensemble
        List<Livre> jamaisEmpruntes = tousLesLivres
            .Where(l => !idsLivresEmpruntes.Contains(l.Id))
            .OrderBy(l => l.Titre)
            .ToList();

        return jamaisEmpruntes;
    }

    /// <summary>Retourne le nombre d'emprunts et de retours, regroupés par mois.</summary>
    public List<(string Mois, int NombreEmprunts, int NombreRetours)> ObtenirActiviteParMois()
    {
        List<Emprunt> tousLesEmprunts = _empruntRepo.ObtenirAvecDetails();

        var parMois = tousLesEmprunts
            .GroupBy(e => new { e.DateEmprunt.Year, e.DateEmprunt.Month })
            .Select(groupe => (
                Mois:           $"{groupe.Key.Month:D2}/{groupe.Key.Year}",
                NombreEmprunts: groupe.Count(),
                NombreRetours:  groupe.Count(e => e.EstRetourne)
            ))
            .OrderBy(x => x.Mois)
            .ToList();

        return parMois;
    }

    /// <summary>Retourne les auteurs avec le nombre de livres et d'exemplaires disponibles.</summary>
    public List<(Auteur Auteur, int NombreLivres, int ExemplairesDisponibles)>
        ObtenirAuteursAvecDisponibilites()
    {
        List<Auteur> auteurs = _auteurRepo.ObtenirAvecLivres();

        var resultats = auteurs
            .Where(a => a.Livres.Count > 0)
            .Select(a => (
                Auteur:                 a,
                NombreLivres:           a.Livres.Count,
                ExemplairesDisponibles: a.Livres.Sum(l => l.ExemplairesDisponibles)
            ))
            .OrderByDescending(x => x.ExemplairesDisponibles)
            .ToList();

        return resultats;
    }

    public List<Categorie> ObtenirCategories()
    {
        return _categorieRepo.ObtenirTout();
    }

    public List<Auteur> ObtenirAuteurs()
    {
        return _auteurRepo.ObtenirTout();
    }

    public void AjouterMembre(Membre m) { _membreRepo.Ajouter(m); }
    public void AjouterLivre(Livre l) { _livreRepo.Ajouter(l); }
}

// ── DTOs (objets de transfert de données pour les rapports) ──────────────────

/// <summary>Statistiques d'une catégorie de livres.</summary>
public class StatistiqueCategorie
{
    public string  NomCategorie      { get; set; } = string.Empty;
    public int     NombreLivres      { get; set; }
    public int     ExemplairesTotaux { get; set; }
    public int     ExemplairesDispos { get; set; }
    public int     NombreEmprunts    { get; set; }
    public decimal PrixMoyen         { get; set; }
}

/// <summary>Ligne du rapport des retards.</summary>
public class RapportRetard
{
    public string   NomMembre       { get; set; } = string.Empty;
    public string   TitreLivre      { get; set; } = string.Empty;
    public DateTime DateRetourPrevu { get; set; }
    public int      JoursDeRetard   { get; set; }
    public decimal  Penalite        { get; set; }
}


