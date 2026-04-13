namespace Bibliotheque.Modeles.Models;

// ─────────────────────────────────────────────────────────────────────────────
//  Concepts POO illustrés dans ce fichier :
//    - Classe abstraite  : Personne ne peut pas être instanciée directement
//    - Héritage          : Membre et Bibliothecaire héritent de Personne
//    - Polymorphisme     : ObtenirRole() est surchargée dans chaque sous-classe
//    - Encapsulation     : propriétés avec get/set contrôlés
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Classe de base abstraite pour toutes les personnes du système.
/// On ne peut pas créer une instance de Personne directement (new Personne() interdit).
/// </summary>
public abstract class Personne
{
    public int      Id               { get; set; }
    public string   Nom              { get; set; } = string.Empty;
    public string   Prenom           { get; set; } = string.Empty;
    public string   Email            { get; set; } = string.Empty;
    public DateTime DateInscription  { get; set; }

    // Propriété calculée : concatène Prenom et Nom
    public string NomComplet => $"{Prenom} {Nom}";

    // Méthode abstraite : chaque sous-classe DOIT implémenter sa version
    public abstract string ObtenirRole();

    public override string ToString()
        => $"[{ObtenirRole()}] {NomComplet} ({Email})";
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente un membre inscrit à la bibliothèque.
/// </summary>
public class Membre : Personne
{
    public string      NumeroMembre          { get; set; } = string.Empty;
    public TypeMembre  Type                  { get; set; }
    public int         NombreEmpruntsMaximum { get; private set; }

    // Collection de navigation EF Core (emprunts du membre)
    public List<Emprunt> Emprunts { get; set; } = new();

    // Constructeur vide requis par EF Core
    public Membre()
    {
        DateInscription       = DateTime.Now;
        Type                  = TypeMembre.Standard;
        NombreEmpruntsMaximum = 3;
    }

    public Membre(string nom, string prenom, string email, TypeMembre type = TypeMembre.Standard)
    {
        Nom            = nom;
        Prenom         = prenom;
        Email          = email;
        Type           = type;
        DateInscription = DateTime.Now;
        NumeroMembre   = GenererNumeroMembre();
        DefinirLimiteEmprunts();
    }

    // Polymorphisme : retourne un rôle différent selon la classe
    public override string ObtenirRole() => "Membre";

    /// <summary>Retourne true si le membre peut encore emprunter un livre.</summary>
    public bool PeutEmprunter(int nombreEmpruntsActifs)
        => nombreEmpruntsActifs < NombreEmpruntsMaximum;

    // La limite d'emprunts varie selon le type de membre (switch expression C# 8)
    private void DefinirLimiteEmprunts()
    {
        NombreEmpruntsMaximum = Type switch
        {
            TypeMembre.Standard   => 3,
            TypeMembre.Premium    => 7,
            TypeMembre.Etudiant   => 5,
            TypeMembre.Enseignant => 10,
            _                     => 3
        };
    }

    private static string GenererNumeroMembre()
        => $"MBR-{DateTime.Now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Représente un bibliothécaire (employé).
/// Hérite de Personne mais a un rôle différent.
/// </summary>
public class Bibliothecaire : Personne
{
    public string Poste { get; set; } = string.Empty;

    public Bibliothecaire() { }

    public Bibliothecaire(string nom, string prenom, string email, string poste)
    {
        Nom             = nom;
        Prenom          = prenom;
        Email           = email;
        Poste           = poste;
        DateInscription = DateTime.Now;
    }

    // Polymorphisme : même méthode, résultat différent
    public override string ObtenirRole() => "Bibliothécaire";
}

// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Énumération des types de membres.</summary>
public enum TypeMembre
{
    Standard,
    Premium,
    Etudiant,
    Enseignant
}
