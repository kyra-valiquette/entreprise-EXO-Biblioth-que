using Bibliotheque.Console.Utils;
using Bibliotheque.Donnees.Interfaces;
using Bibliotheque.Modeles.Models;
using Bibliotheque.Services;
using System;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Bibliotheque.Console.Menus;

/// <summary>
/// Gère toute la navigation de l'application console.
/// Chaque section du menu appelle les bonnes méthodes des repositories ou du service.
/// </summary>
public class MenuPrincipal
{
    private readonly BibliothequeService  _service;
    private readonly ILivreRepository    _livreRepo;
    private readonly IMembreRepository   _membreRepo;
    private readonly IEmpruntRepository  _empruntRepo;
    private readonly IAuteurRepository   _auteurRepo;

    public MenuPrincipal(
        BibliothequeService  service,
        ILivreRepository     livreRepo,
        IMembreRepository    membreRepo,
        IEmpruntRepository   empruntRepo,
        IAuteurRepository    auteurRepo)
    {
        _service     = service;
        _livreRepo   = livreRepo;
        _membreRepo  = membreRepo;
        _empruntRepo = empruntRepo;
        _auteurRepo  = auteurRepo;
    }

    /// <summary>Point d'entrée : lance la boucle principale du menu.</summary>
    public void Demarrer()
    {
        bool continuer = true;

        while (continuer)
        {
            ConsoleHelper.Titre("Bibliothèque du Cégep — Système de gestion");
            System.Console.WriteLine();
            System.Console.WriteLine("  1. Livres");
            System.Console.WriteLine("  2. Membres");
            System.Console.WriteLine("  3. Emprunts");
            System.Console.WriteLine("  4. Rapports");
            System.Console.WriteLine("  0. Quitter");

            string choix = ConsoleHelper.LireTexte("Votre choix");

            switch (choix)
            {
                case "1": MenuLivres();   break;
                case "2": MenuMembres();  break;
                case "3": MenuEmprunts(); break;
                case "4": MenuRapports(); break;
                case "0": continuer = false; break;
            }
        }

        System.Console.WriteLine("\n  Au revoir !\n");
    }

    // ═══════════════════════════════════════════════════════════════════
    //  SECTION LIVRES
    // ═══════════════════════════════════════════════════════════════════

    private void MenuLivres()
    {
        bool retour = false;

        while (!retour)
        {
            ConsoleHelper.Titre("Gestion des livres");
            System.Console.WriteLine("  1. Lister tous les livres");
            System.Console.WriteLine("  2. Livres disponibles seulement");
            System.Console.WriteLine("  3. Rechercher par titre");
            System.Console.WriteLine("  4. Livres par catégorie");
            System.Console.WriteLine("  5. Livres d'un auteur");
            System.Console.WriteLine("  6. Ajouter un nouveau livre");
            System.Console.WriteLine("  0. Retour");

            string choix = ConsoleHelper.LireTexte("Votre choix");

            switch (choix)
            {
                case "1": AfficherTousLesLivres();   break;
                case "2": AfficherLivresDisponibles(); break;
                case "3": RechercherLivre();          break;
                case "4": LivresParCategorie();       break;
                case "5": LivresParAuteur();          break;
                case "6": AjouterNouveauLivre();        break;
                case "0": retour = true;              break;
            }
        }
    }


    private void AjouterNouveauLivre()
    {
        Livre livre = new Livre();

        // --- AUTEURS ---
        List<Auteur> auteurs = _service.ObtenirAuteurs();

        System.Console.WriteLine($" {"Id",7} {"Auteur",-30}");
        ConsoleHelper.Separateur();

        foreach (Auteur a in auteurs)
            System.Console.WriteLine($" {a.Id,7} {a.NomComplet,-30}");

        Auteur auteurChoisi = null;

        while (auteurChoisi == null)
        {
            string choix = ConsoleHelper.LireTexte("Choisissez un auteur");

            if (int.TryParse(choix, out int idChoisi))
            {
                auteurChoisi = auteurs.FirstOrDefault(a => a.Id == idChoisi);

                if (auteurChoisi == null)
                    System.Console.WriteLine("Auteur invalide, réessayez.");
            }
            else
            {
                System.Console.WriteLine("Entrée invalide, réessayez.");
            }
        }

        livre.Auteur = auteurChoisi;

        // --- CATEGORIES ---
        var categories = _service.ObtenirCategories();

        System.Console.WriteLine($" {"Id",7} {"Catégorie",-30}");
        ConsoleHelper.Separateur();

        foreach (Categorie c in categories)
            System.Console.WriteLine($"{c.Id,7} {c.Nom,-30}");

        Categorie categorieChoisie = null;

        while (categorieChoisie == null)
        {
            string choix = ConsoleHelper.LireTexte("Choisissez une catégorie");

            if (int.TryParse(choix, out int idCat))
            {
                categorieChoisie = categories.FirstOrDefault(c => c.Id == idCat);

                if (categorieChoisie == null)
                    System.Console.WriteLine("Catégorie invalide, réessayez.");
            }
            else
            {
                System.Console.WriteLine("Entrée invalide, réessayez.");
            }
        }

        livre.Categorie = categorieChoisie;
        string titre = ConsoleHelper.LireTexte("Écrivez le titre");
        livre.Titre = titre;
        string ISBN = ConsoleHelper.LireTexte("Écrivez le ISBN");
        livre.ISBN = ISBN;
        string annee = ConsoleHelper.LireTexte("Écrivez l'année de publication");

        int parsedAnnee;
        while (!int.TryParse(annee, out parsedAnnee))
        {
            System.Console.WriteLine("Année invalide. Veuillez entrer un nombre.");
            annee = ConsoleHelper.LireTexte("Écrivez l'année de publication");
        }
        livre.AnneePublication = parsedAnnee;

        string prix = ConsoleHelper.LireTexte("Écrivez le prix");
        int parsedPrix;
        while (!int.TryParse(prix, out parsedPrix))
        {
            System.Console.WriteLine("Année invalide. Veuillez entrer un nombre.");
            prix = ConsoleHelper.LireTexte("Écrivez le prix");
        }
        livre.Prix = parsedPrix;
        string nombreExemp = ConsoleHelper.LireTexte("Écrivez le nombre d'exemplaires");
        int parsedNb;
        while (!int.TryParse(nombreExemp, out parsedNb))
        {
            System.Console.WriteLine("Année invalide. Veuillez entrer un nombre.");
            nombreExemp = ConsoleHelper.LireTexte("Écrivez le nombre d'exemplaires");
        }
        livre.NombreExemplaires = parsedNb;
        _service.AjouterLivre(livre);
    }

    private void AfficherTousLesLivres()
    {
        ConsoleHelper.SousTitre("Tous les livres");
        List<Livre> livres = _livreRepo.ObtenirAvecAuteur();

        if (livres.Count == 0)
        {
            ConsoleHelper.Info("Aucun livre trouvé.");
        }
        else
        {
            // Trier par titre avec LINQ
            List<Livre> livresTries = livres.OrderBy(l => l.Titre).ToList();

            int numero = 1;
            foreach (Livre livre in livresTries)
                ConsoleHelper.AfficherLivre(livre, numero++);

            ConsoleHelper.Separateur();
            ConsoleHelper.Info($"Total : {livres.Count} livre(s)");
        }

        ConsoleHelper.Pause();
    }

    private void AfficherLivresDisponibles()
    {
        ConsoleHelper.SousTitre("Livres disponibles");
        List<Livre> livres = _livreRepo.ObtenirDisponibles();

        if (livres.Count == 0)
        {
            ConsoleHelper.Info("Aucun livre disponible.");
        }
        else
        {
            int numero = 1;
            foreach (Livre livre in livres)
                ConsoleHelper.AfficherLivre(livre, numero++);

            ConsoleHelper.Separateur();
            ConsoleHelper.Info($"{livres.Count} livre(s) disponible(s)");
        }

        ConsoleHelper.Pause();
    }

    private void RechercherLivre()
    {
        string motCle = ConsoleHelper.LireTexte("Mot-clé de recherche");
        if (string.IsNullOrWhiteSpace(motCle)) return;

        ConsoleHelper.SousTitre($"Résultats pour \"{motCle}\"");
        List<Livre> livres = _livreRepo.RechercherParTitre(motCle);

        if (livres.Count == 0)
        {
            ConsoleHelper.Info("Aucun résultat.");
        }
        else
        {
            int numero = 1;
            foreach (Livre livre in livres)
                ConsoleHelper.AfficherLivre(livre, numero++);
        }

        ConsoleHelper.Pause();
    }

    private void LivresParCategorie()
    {
        ConsoleHelper.SousTitre("Choisir une catégorie");

        // Charger tous les livres et extraire les catégories distinctes
        List<Livre> tousLesLivres = _livreRepo.ObtenirAvecAuteur();

        // Grouper par catégorie et créer une liste affichable
        var groupes = tousLesLivres
            .GroupBy(l => l.Categorie!)
            .OrderBy(g => g.Key.Nom)
            .ToList();

        for (int i = 0; i < groupes.Count; i++)
        {
            string nom    = groupes[i].Key.Nom;
            int    nombre = groupes[i].Count();
            System.Console.WriteLine($"  {i + 1}. {nom} ({nombre} livre(s))");
        }

        string saisie = ConsoleHelper.LireTexte("Numéro de catégorie");

        if (!int.TryParse(saisie, out int choix) || choix < 1 || choix > groupes.Count)
            return;

        Categorie categorieChoisie = groupes[choix - 1].Key;
        List<Livre> livresCat = _livreRepo.ObtenirParCategorie(categorieChoisie.Id);

        ConsoleHelper.SousTitre($"Livres — {categorieChoisie.Nom}");
        int numero = 1;
        foreach (Livre livre in livresCat)
            ConsoleHelper.AfficherLivre(livre, numero++);

        ConsoleHelper.Pause();
    }

    private void LivresParAuteur()
    {
        string motCle = ConsoleHelper.LireTexte("Nom de l'auteur");
        if (string.IsNullOrWhiteSpace(motCle)) return;

        List<Auteur> auteursTrouves = _auteurRepo.RechercherParNom(motCle);

        if (auteursTrouves.Count == 0)
        {
            ConsoleHelper.Info("Auteur introuvable.");
            ConsoleHelper.Pause();
            return;
        }

        // Prendre le premier résultat
        Auteur auteur = auteursTrouves[0];
        List<Livre> livres = _livreRepo.ObtenirParAuteur(auteur.Id);

        ConsoleHelper.SousTitre($"Livres de {auteur.NomComplet}");
        int numero = 1;
        foreach (Livre livre in livres)
            ConsoleHelper.AfficherLivre(livre, numero++);

        ConsoleHelper.Pause();
    }

    // ═══════════════════════════════════════════════════════════════════
    //  SECTION MEMBRES
    // ═══════════════════════════════════════════════════════════════════

    private void MenuMembres()
    {
        bool retour = false;

        while (!retour)
        {
            ConsoleHelper.Titre("Gestion des membres");
            System.Console.WriteLine("  1. Lister tous les membres");
            System.Console.WriteLine("  2. Membres avec leurs emprunts actifs");
            System.Console.WriteLine("  3. Membres par type");
            System.Console.WriteLine("  4. Ajouter un nouveau membre");
            System.Console.WriteLine("  0. Retour");

            string choix = ConsoleHelper.LireTexte("Votre choix");

            switch (choix)
            {
                case "1": AfficherTousLesMembres();       break;
                case "2": AfficherMembresAvecEmprunts();  break;
                case "3": MembresParType();               break;
                case "4": AjouterNouveauMembre();         break;
                case "0": retour = true;                  break;
            }
        }
    }

    private void AfficherTousLesMembres()
    {
        ConsoleHelper.SousTitre("Tous les membres");

        List<Membre> membres = _membreRepo.ObtenirTout()
                                          .OrderBy(m => m.Nom)
                                          .ToList();

        foreach (Membre membre in membres)
            ConsoleHelper.AfficherMembre(membre);

        ConsoleHelper.Separateur();
        ConsoleHelper.Info($"Total : {membres.Count} membre(s)");
        ConsoleHelper.Pause();
    }

    private void AfficherMembresAvecEmprunts()
    {
        ConsoleHelper.SousTitre("Membres avec emprunts actifs");

        List<Membre> tousMembres = _membreRepo.ObtenirAvecEmprunts();

        // Garder seulement les membres qui ont au moins un emprunt en cours
        List<Membre> membresActifs = tousMembres
            .Where(m => m.Emprunts.Any(e => e.Statut == StatutEmprunt.EnCours))
            .OrderByDescending(m => m.Emprunts.Count(e => e.Statut == StatutEmprunt.EnCours))
            .ToList();

        if (membresActifs.Count == 0)
        {
            ConsoleHelper.Info("Aucun emprunt actif en ce moment.");
        }
        else
        {
            foreach (Membre membre in membresActifs)
            {
                ConsoleHelper.AfficherMembre(membre);

                List<Emprunt> empruntsActifs = membre.Emprunts
                    .Where(e => e.Statut == StatutEmprunt.EnCours)
                    .ToList();

                foreach (Emprunt emprunt in empruntsActifs)
                {
                    System.Console.ForegroundColor = ConsoleColor.DarkGray;
                    System.Console.WriteLine($"        → {emprunt.Livre?.Titre ?? "?"} " +
                                             $"(retour : {emprunt.DateRetourPrevue:dd/MM/yyyy})");
                    System.Console.ResetColor();
                }
            }
        }

        ConsoleHelper.Pause();
    }

    private void MembresParType()
    {
        ConsoleHelper.SousTitre("Membres groupés par type");

        List<Membre> membres = _membreRepo.ObtenirTout();

        // Grouper les membres par type et afficher chaque groupe
        var groupes = membres
            .GroupBy(m => m.Type)
            .OrderBy(g => g.Key.ToString())
            .ToList();

        foreach (var groupe in groupes)
        {
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine($"\n  {groupe.Key} ({groupe.Count()} membre(s))");
            System.Console.ResetColor();

            foreach (Membre m in groupe.OrderBy(m => m.Nom))
                System.Console.WriteLine($"     {m.NomComplet,-30} {m.Email}");
        }

        ConsoleHelper.Pause();
    }

    private void AjouterNouveauMembre()
    {
        ConsoleHelper.Titre("Création d'un nouveau membre");
        Membre membre;
        string nom = ConsoleHelper.LireTexte("Nom");
        string prenom = ConsoleHelper.LireTexte("Prenom");
        string email = ConsoleHelper.LireTexte("E-mail"); 
        string type = ConsoleHelper.LireTexte("Type (1=Standard 2=Étudiant 3=Premium 4=Enseignant)");
        TypeMembre enumType;
        if (int.TryParse(type, out int result))
        {
            switch (result)
            {
                case 1:
                    enumType = TypeMembre.Standard; break;
                case 2:
                    enumType = TypeMembre.Etudiant; break;
                case 3:
                    enumType = TypeMembre.Premium; break;
                case 4:
                    enumType = TypeMembre.Enseignant; break;
                default:
                    System.Console.WriteLine("Le type doit être entre 1-4.");
                    AjouterNouveauMembre();
                    return;
            }
        } else
        {
            System.Console.WriteLine("Le type doit être entre 1-4.");
            AjouterNouveauMembre();
            return;
        }
            
        if(!string.IsNullOrWhiteSpace(email))
        {
            membre = new Membre(nom, prenom, email, enumType);
            _service.AjouterMembre(membre);
        } else
        {
            System.Console.WriteLine("Le email est obligatoire.");
            AjouterNouveauMembre();
            return;
        }
            
    }

    

    // ═══════════════════════════════════════════════════════════════════
    //  SECTION EMPRUNTS
    // ═══════════════════════════════════════════════════════════════════

    private void MenuEmprunts()
    {
        bool retour = false;

        while (!retour)
        {
            ConsoleHelper.Titre("Gestion des emprunts");
            System.Console.WriteLine("  1. Emprunts en cours");
            System.Console.WriteLine("  2. Emprunts en retard");
            System.Console.WriteLine("  3. Emprunter un livre");
            System.Console.WriteLine("  4. Retourner un livre");
            System.Console.WriteLine("  5. Historique complet");
            System.Console.WriteLine("  0. Retour");

            string choix = ConsoleHelper.LireTexte("Votre choix");

            switch (choix)
            {
                case "1": AfficherEmpruntsEnCours();  break;
                case "2": AfficherEmpruntsEnRetard(); break;
                case "3": NouvelEmprunt();            break;
                case "4": RetournerLivre();           break;
                case "5": AfficherHistorique();       break;
                case "0": retour = true;              break;
            }
        }
    }

    private void AfficherEmpruntsEnCours()
    {
        ConsoleHelper.SousTitre("Emprunts en cours");
        List<Emprunt> emprunts = _empruntRepo.ObtenirEnCours();

        if (emprunts.Count == 0)
        {
            ConsoleHelper.Info("Aucun emprunt en cours.");
        }
        else
        {
            foreach (Emprunt emprunt in emprunts)
                ConsoleHelper.AfficherEmprunt(emprunt);

            ConsoleHelper.Separateur();
            ConsoleHelper.Info($"Total : {emprunts.Count} emprunt(s) actif(s)");
        }

        ConsoleHelper.Pause();
    }

    private void AfficherEmpruntsEnRetard()
    {
        ConsoleHelper.SousTitre("Emprunts en retard");
        List<Emprunt> emprunts = _empruntRepo.ObtenirEnRetard();

        if (emprunts.Count == 0)
        {
            ConsoleHelper.Succes("Aucun emprunt en retard !");
        }
        else
        {
            foreach (Emprunt emprunt in emprunts)
                ConsoleHelper.AfficherEmprunt(emprunt);

            // Calculer la pénalité totale
            decimal totalPenalites = emprunts.Sum(e => e.PenaliteRetard);

            ConsoleHelper.Separateur();
            ConsoleHelper.Erreur($"{emprunts.Count} emprunt(s) en retard — " +
                                  $"Pénalités totales : {totalPenalites:C}");
        }

        ConsoleHelper.Pause();
    }

    private void NouvelEmprunt()
    {
        ConsoleHelper.SousTitre("Nouvel emprunt");

        string idMembreStr = ConsoleHelper.LireTexte("ID du membre");
        string idLivreStr  = ConsoleHelper.LireTexte("ID du livre");

        // Valider que les deux valeurs sont des entiers
        if (!int.TryParse(idMembreStr, out int idMembre) ||
            !int.TryParse(idLivreStr,  out int idLivre))
        {
            ConsoleHelper.Erreur("ID invalide. Veuillez entrer un nombre entier.");
            ConsoleHelper.Pause();
            return;
        }

        (bool succes, string message) = _service.EmprunterLivre(idMembre, idLivre);

        if (succes)
            ConsoleHelper.Succes(message);
        else
            ConsoleHelper.Erreur(message);

        ConsoleHelper.Pause();
    }

    private void RetournerLivre()
    {
        ConsoleHelper.SousTitre("Retourner un livre");

        // Afficher d'abord les emprunts en cours pour aider l'utilisateur
        AfficherEmpruntsEnCours();

        string idStr = ConsoleHelper.LireTexte("ID de l'emprunt à retourner");

        if (!int.TryParse(idStr, out int idEmprunt))
        {
            ConsoleHelper.Erreur("ID invalide.");
            ConsoleHelper.Pause();
            return;
        }

        (bool succes, string message) = _service.RetournerLivre(idEmprunt);

        if (succes)
            ConsoleHelper.Succes(message);
        else
            ConsoleHelper.Erreur(message);

        ConsoleHelper.Pause();
    }

    private void AfficherHistorique()
    {
        ConsoleHelper.SousTitre("Historique complet des emprunts");

        List<Emprunt> emprunts = _empruntRepo.ObtenirAvecDetails()
                                              .OrderByDescending(e => e.DateEmprunt)
                                              .ToList();

        foreach (Emprunt emprunt in emprunts)
            ConsoleHelper.AfficherEmprunt(emprunt);

        // Quelques statistiques rapides
        int total     = emprunts.Count;
        int retournes = emprunts.Count(e => e.EstRetourne);
        int enCours   = total - retournes;

        ConsoleHelper.Separateur();
        ConsoleHelper.Info($"Total : {total}  |  Retournés : {retournes}  |  En cours : {enCours}");
        ConsoleHelper.Pause();
    }

    // ═══════════════════════════════════════════════════════════════════
    //  SECTION RAPPORTS
    // ═══════════════════════════════════════════════════════════════════

    private void MenuRapports()
    {
        bool retour = false;

        while (!retour)
        {
            ConsoleHelper.Titre("Rapports");
            System.Console.WriteLine("  1. Top 5 livres les plus empruntés");
            System.Console.WriteLine("  2. Membres les plus actifs");
            System.Console.WriteLine("  3. Statistiques par catégorie");
            System.Console.WriteLine("  4. Rapport des retards et pénalités");
            System.Console.WriteLine("  5. Livres jamais empruntés");
            System.Console.WriteLine("  6. Activité par mois");
            System.Console.WriteLine("  7. Auteurs et disponibilités");
            System.Console.WriteLine("  0. Retour");

            string choix = ConsoleHelper.LireTexte("Votre choix");

            switch (choix)
            {
                case "1": RapportLivresPopulaires();      break;
                case "2": RapportMembresActifs();         break;
                case "3": RapportCategories();            break;
                case "4": RapportRetards();               break;
                case "5": RapportLivresJamaisEmpruntes(); break;
                case "6": RapportActiviteMois();          break;
                case "7": RapportAuteurs();               break;
                case "0": retour = true;                  break;
            }
        }
    }

    private void RapportLivresPopulaires()
    {
        ConsoleHelper.SousTitre("Top 5 livres les plus empruntés");

        var resultats = _service.ObtenirLivresLesPlusEmpruntes(5);

        if (resultats.Count == 0)
        {
            ConsoleHelper.Info("Pas encore d'emprunts enregistrés.");
            ConsoleHelper.Pause();
            return;
        }

        int rang = 1;
        foreach (var (livre, nombreEmprunts) in resultats)
        {
            // Le premier est en jaune, les autres en blanc
            System.Console.ForegroundColor = rang == 1 ? ConsoleColor.Yellow : ConsoleColor.White;
            System.Console.WriteLine($"  {rang,2}. {livre.Titre,-40} {nombreEmprunts,3} emprunt(s)");
            System.Console.ResetColor();
            rang++;
        }

        ConsoleHelper.Pause();
    }

    private void RapportMembresActifs()
    {
        ConsoleHelper.SousTitre("Membres les plus actifs");

        var resultats = _service.ObtenirMembresLesPlusActifs(5);

        if (resultats.Count == 0)
        {
            ConsoleHelper.Info("Aucun emprunt actif en ce moment.");
            ConsoleHelper.Pause();
            return;
        }

        foreach (var (membre, empruntsActifs) in resultats)
            System.Console.WriteLine($"  {membre.NomComplet,-30} {empruntsActifs} emprunt(s) actif(s)");

        ConsoleHelper.Pause();
    }

    private void RapportCategories()
    {
        ConsoleHelper.SousTitre("Statistiques par catégorie");
        System.Console.WriteLine($"  {"Catégorie",-20} {"Livres",6}  {"Dispos",9}  {"Emprunts",9}  {"Prix moy",8}");
        ConsoleHelper.Separateur();

        List<StatistiqueCategorie> stats = _service.ObtenirStatistiquesParCategorie();

        foreach (StatistiqueCategorie stat in stats)
            ConsoleHelper.AfficherStatistiquesCategorie(stat);

        ConsoleHelper.Pause();
    }

    private void RapportRetards()
    {
        ConsoleHelper.SousTitre("Rapport des retards et pénalités");

        List<RapportRetard> rapport = _service.ObtenirRapportRetards();

        if (rapport.Count == 0)
        {
            ConsoleHelper.Succes("Aucun retard en ce moment !");
            ConsoleHelper.Pause();
            return;
        }

        System.Console.WriteLine($"  {"Membre",-25} {"Livre",-30} {"Jours",5}  {"Pénalité",8}");
        ConsoleHelper.Separateur();

        foreach (RapportRetard ligne in rapport)
            ConsoleHelper.AfficherRapportRetard(ligne);

        decimal totalPenalites = rapport.Sum(r => r.Penalite);
        ConsoleHelper.Separateur();
        ConsoleHelper.Erreur($"Pénalités totales : {totalPenalites:C}");
        ConsoleHelper.Pause();
    }

    private void RapportLivresJamaisEmpruntes()
    {
        ConsoleHelper.SousTitre("Livres jamais empruntés");

        List<Livre> livres = _service.ObtenirLivresJamaisEmpruntes();

        if (livres.Count == 0)
        {
            ConsoleHelper.Succes("Tous les livres ont été empruntés au moins une fois !");
        }
        else
        {
            int numero = 1;
            foreach (Livre livre in livres)
                ConsoleHelper.AfficherLivre(livre, numero++);
        }

        ConsoleHelper.Pause();
    }

    private void RapportActiviteMois()
    {
        ConsoleHelper.SousTitre("Activité par mois");

        var activite = _service.ObtenirActiviteParMois();

        if (activite.Count == 0)
        {
            ConsoleHelper.Info("Pas encore d'historique.");
            ConsoleHelper.Pause();
            return;
        }

        System.Console.WriteLine($"  {"Mois",-10}  {"Emprunts",9}  {"Retours",8}");
        ConsoleHelper.Separateur();

        foreach (var (mois, emprunts, retours) in activite)
            System.Console.WriteLine($"  {mois,-10}  {emprunts,9}  {retours,8}");

        ConsoleHelper.Pause();
    }

    private void RapportAuteurs()
    {
        ConsoleHelper.SousTitre("Auteurs et disponibilités");

        var resultats = _service.ObtenirAuteursAvecDisponibilites();

        System.Console.WriteLine($"  {"Auteur",-30}  {"Livres",7}  {"Dispos",7}");
        ConsoleHelper.Separateur();

        foreach (var (auteur, nbLivres, dispos) in resultats)
            System.Console.WriteLine($"  {auteur.NomComplet,-30}  {nbLivres,7}  {dispos,7}");

        ConsoleHelper.Pause();
    }
}
