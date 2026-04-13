using Bibliotheque.Console.Utils;
using Bibliotheque.Modeles.Models;

namespace Bibliotheque.Console.Exercices;

/// <summary>
/// Exécute toutes les méthodes d'ExercicesLinq et affiche les résultats.
/// Pour activer, décommenter les lignes correspondantes dans Program.cs.
/// </summary>
public static class ExercicesRunner
{
    public static void ExecuterTous(ExercicesLinq exercices)
    {
        ConsoleHelper.Titre("Résultats des exercices LINQ");

        // ── Exercice 1 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 1 — Livres publiés après 1950");
        List<Livre> ex1 = exercices.Ex01_LivresApresAnnee(1950);
        if (ex1.Count == 0)
        {
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ?");
        }
        else
        {
            foreach (Livre l in ex1)
                ConsoleHelper.Info($"{l.Titre} ({l.AnneePublication}) — {l.Auteur?.NomComplet}");
        }

        // ── Exercice 2 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 2 — Membres inscrits depuis moins de 6 mois");
        List<Membre> ex2 = exercices.Ex02_MembresRecents();
        if (ex2.Count == 0)
        {
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ? (Ou aucun membre récent)");
        }
        else
        {
            foreach (Membre m in ex2)
                ConsoleHelper.Info($"{m.NomComplet} — inscrit le {m.DateInscription:dd/MM/yyyy}");
        }

        // ── Exercice 3 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 3 — Valeur totale du catalogue");
        decimal ex3 = exercices.Ex03_ValeurTotaleCatalogue();
        if (ex3 == 0)
            ConsoleHelper.Erreur("Résultat = 0 — méthode non complétée ?");
        else
            ConsoleHelper.Succes($"Valeur totale du catalogue : {ex3:C}");

        // ── Exercice 4 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 4 — Auteur le plus productif");
        (Auteur? auteur, int nbLivres) = exercices.Ex04_AuteurLePlusProductif();
        if (auteur == null)
            ConsoleHelper.Erreur("Résultat null — méthode non complétée ?");
        else
            ConsoleHelper.Succes($"{auteur.NomComplet} avec {nbLivres} livre(s)");

        // ── Exercice 5 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 5 — Moyenne d'emprunts par membre actif");
        double ex5 = exercices.Ex05_MoyenneEmpruntsParMembre();
        if (ex5 == 0)
            ConsoleHelper.Erreur("Résultat = 0 — méthode non complétée ?");
        else
            ConsoleHelper.Succes($"Moyenne : {ex5:F2} emprunt(s) par membre");

        // ── Exercice 6 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 6 — Livres disponibles Romans ou Science-Fiction");
        List<Livre> ex6 = exercices.Ex06_LivresRomanOuScienceFiction();
        if (ex6.Count == 0)
        {
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ?");
        }
        else
        {
            foreach (Livre l in ex6)
                ConsoleHelper.Info($"{l.Titre} [{l.Categorie?.Nom}]");
        }

        // ── Exercice 7 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 7 — Membres ayant emprunté un livre contenant \"1984\"");
        List<string> ex7 = exercices.Ex07_MembresAyantEmprunte("1984");
        if (ex7.Count == 0)
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ?");
        else
            foreach (string nom in ex7)
                ConsoleHelper.Info(nom);

        // ── Exercice 8 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 8 — Catégories sans aucun emprunt");
        List<string> ex8 = exercices.Ex08_CategoriesSansEmprunt();
        if (ex8.Count == 0)
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ? (Ou toutes empruntées)");
        else
            foreach (string nom in ex8)
                ConsoleHelper.Info(nom);

        // ── Exercice 9 ──────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 9 — Page 2 des livres (5 par page)");
        List<Livre> ex9 = exercices.Ex09_LivresPagines(pageNumero: 2, taillePage: 5);
        if (ex9.Count == 0)
        {
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ?");
        }
        else
        {
            int position = 6; // Page 2 commence à la position 6
            foreach (Livre l in ex9)
                ConsoleHelper.Info($"{position++}. {l.Titre}");
        }

        // ── Exercice 10 ─────────────────────────────────────────────────
        ConsoleHelper.SousTitre("Ex 10 — Rapport des pénalités de retard");
        List<RapportPenalite> ex10 = exercices.Ex10_RapportPenalites();
        if (ex10.Count == 0)
        {
            ConsoleHelper.Erreur("Aucun résultat — méthode non complétée ? (Ou aucun retard)");
        }
        else
        {
            System.Console.WriteLine($"  {"Membre",-28}  {"Retards",8}  {"Pénalité",10}");
            ConsoleHelper.Separateur();
            foreach (RapportPenalite r in ex10)
                ConsoleHelper.Info($"{r.NomMembre,-28}  {r.NombreRetards,8}  {r.PenaliteTotale,10:C}");
        }

        ConsoleHelper.Pause();
    }
}
