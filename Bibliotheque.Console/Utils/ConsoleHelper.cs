using Bibliotheque.Modeles.Models;
using Bibliotheque.Services;

namespace Bibliotheque.Console.Utils;

/// <summary>
/// Classe utilitaire pour l'affichage dans la console.
/// Regroupe toutes les méthodes d'affichage en un seul endroit (principe DRY).
/// </summary>
public static class ConsoleHelper
{
    private const int LargeurLigne = 80;

    // ── Méthodes d'affichage générales ────────────────────────────────

    public static void Titre(string texte)
    {
        System.Console.WriteLine();
        System.Console.ForegroundColor = ConsoleColor.Cyan;
        System.Console.WriteLine(new string('═', LargeurLigne));
        System.Console.WriteLine($"  {texte.ToUpper()}");
        System.Console.WriteLine(new string('═', LargeurLigne));
        System.Console.ResetColor();
    }

    public static void SousTitre(string texte)
    {
        System.Console.WriteLine();
        System.Console.ForegroundColor = ConsoleColor.Yellow;
        System.Console.WriteLine($"  ── {texte} ──");
        System.Console.ResetColor();
    }

    public static void Succes(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Green;
        System.Console.WriteLine($"  ✓  {message}");
        System.Console.ResetColor();
    }

    public static void Erreur(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"  ✗  {message}");
        System.Console.ResetColor();
    }

    public static void Info(string message)
    {
        System.Console.ForegroundColor = ConsoleColor.Gray;
        System.Console.WriteLine($"     {message}");
        System.Console.ResetColor();
    }

    public static void Separateur()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine($"  {new string('─', LargeurLigne - 2)}");
        System.Console.ResetColor();
    }

    // ── Affichage des entités ─────────────────────────────────────────

    public static void AfficherLivre(Livre livre, int numero = 0)
    {
        string prefixe = numero > 0 ? $"  {numero,2}. " : "     ";
        System.Console.WriteLine($"{prefixe}{livre.Titre}");

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine($"       Auteur  : {livre.Auteur?.NomComplet ?? "-"}");
        System.Console.WriteLine($"       Catég.  : {livre.Categorie?.Nom ?? "-"}  |  " +
                                  $"Année : {livre.AnneePublication}  |  " +
                                  $"Dispo : {livre.ExemplairesDisponibles}/{livre.NombreExemplaires}  |  " +
                                  $"Prix : {livre.Prix:C}");
        System.Console.ResetColor();
    }

    public static void AfficherMembre(Membre membre)
    {
        System.Console.WriteLine($"  [{membre.NumeroMembre}] {membre.NomComplet}");

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.WriteLine($"     Email : {membre.Email}  |  " +
                                  $"Type : {membre.Type}  |  " +
                                  $"Limite : {membre.NombreEmpruntsMaximum} emprunt(s)");
        System.Console.ResetColor();
    }

    public static void AfficherEmprunt(Emprunt emprunt)
    {
        // Couleur selon l'état de l'emprunt
        ConsoleColor couleur;
        if (emprunt.EstEnRetard)
            couleur = ConsoleColor.Red;
        else if (emprunt.EstRetourne)
            couleur = ConsoleColor.DarkGray;
        else
            couleur = ConsoleColor.White;

        System.Console.ForegroundColor = couleur;
        System.Console.WriteLine($"  #{emprunt.Id,-4} {emprunt.Livre?.Titre ?? "?",-35} " +
                                  $"{emprunt.Membre?.NomComplet ?? "?",-20} " +
                                  $"{emprunt.Statut,-10}");

        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        string retardInfo = emprunt.EstEnRetard
            ? $"  ⚠ {emprunt.JoursDeRetard}j retard ({emprunt.PenaliteRetard:C})"
            : "";
        System.Console.WriteLine($"       Emprunté le {emprunt.DateEmprunt:dd/MM/yyyy}  |  " +
                                  $"Retour prévu : {emprunt.DateRetourPrevue:dd/MM/yyyy}" +
                                  retardInfo);
        System.Console.ResetColor();
    }

    public static void AfficherStatistiquesCategorie(StatistiqueCategorie stat)
    {
        System.Console.WriteLine($"  {stat.NomCategorie,-20} " +
                                  $"Livres: {stat.NombreLivres,3}  |  " +
                                  $"Dispos: {stat.ExemplairesDispos,3}/{stat.ExemplairesTotaux,3}  |  " +
                                  $"Emprunts: {stat.NombreEmprunts,4}  |  " +
                                  $"Prix moy: {stat.PrixMoyen:C}");
    }

    public static void AfficherRapportRetard(RapportRetard rapport)
    {
        System.Console.ForegroundColor = ConsoleColor.Red;
        System.Console.WriteLine($"  {rapport.NomMembre,-25} {rapport.TitreLivre,-30} " +
                                  $"{rapport.JoursDeRetard,3}j  {rapport.Penalite:C}");
        System.Console.ResetColor();
    }

    // ── Interactions utilisateur ──────────────────────────────────────

    public static void Pause()
    {
        System.Console.ForegroundColor = ConsoleColor.DarkGray;
        System.Console.Write("\n  [Appuyer sur ENTRÉE pour continuer...]");
        System.Console.ResetColor();
        System.Console.ReadLine();
    }

    public static string LireTexte(string invite)
    {
        System.Console.ForegroundColor = ConsoleColor.White;
        System.Console.Write($"\n  {invite}: ");
        System.Console.ResetColor();
        return System.Console.ReadLine()?.Trim() ?? string.Empty;
    }
}
