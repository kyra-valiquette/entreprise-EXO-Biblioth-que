# Bibliothèque du Cégep — Application multi-projets
### 420-413 — Développement d'applications pour entreprises

Application console C# démontrant les notions du cours :
POO, LINQ, EF Core, patron Repository, injection de dépendances,
et architecture en couches avec plusieurs projets.

---

## Structure de la solution

```
BibliothequeApp.sln
│
├── Bibliotheque.Modeles/           ← Couche 1 : Modèles de données
│   └── Models/
│       ├── Personne.cs             Personne (abstraite), Membre, Bibliothecaire, TypeMembre
│       ├── Livre.cs                Livre, Auteur, Categorie
│       └── Emprunt.cs              Emprunt, StatutEmprunt
│
├── Bibliotheque.Donnees/           ← Couche 2 : Accès aux données
│   ├── Interfaces/
│   │   └── IRepositories.cs        IRepository<T> générique + interfaces spécifiques
│   ├── Data/
│   │   └── BibliothequeContext.cs  DbContext EF Core, configuration des tables
│   ├── Repositories/
│   │   ├── RepositoryBase.cs       Classe générique de base (CRUD commun)
│   │   ├── LivreRepositories.cs    LivreRepository, AuteurRepository, CategorieRepository
│   │   └── MembreEmpruntRepositories.cs  MembreRepository, EmpruntRepository
│   └── Seeders/
│       └── DatabaseSeeder.cs       Données de test insérées au premier démarrage
│
├── Bibliotheque.Services/          ← Couche 3 : Logique métier
│   └── BibliothequeService.cs      Emprunts, retours, rapports LINQ, DTOs
│
└── Bibliotheque.Console/           ← Couche 4 : Interface utilisateur
    ├── Program.cs                  Point d'entrée, composition des dépendances
    ├── Menus/
    │   └── MenuPrincipal.cs        Navigation console, affichage
    ├── Utils/
    │   └── ConsoleHelper.cs        Méthodes d'affichage formaté
    └── Exercices/
        ├── ExercicesLinq.cs        ← FICHIER ÉTUDIANT (TODO à compléter)
        ├── ExercicesRunner.cs      Affiche les résultats de chaque exercice
        └── ExercicesSolutions.cs   ← FICHIER PROFESSEUR (ne pas distribuer)
```

### Pourquoi plusieurs projets ?

| Projet | Rôle | Dépend de |
|---|---|---|
| `Bibliotheque.Modeles` | Définit les classes métier | Rien |
| `Bibliotheque.Donnees` | Accès à la BD, repositories | Modeles |
| `Bibliotheque.Services` | Logique métier, rapports | Donnees |
| `Bibliotheque.Console` | Interface utilisateur | Services + Donnees |

Cette séparation permet de remplacer la console par une API Web ou une
interface graphique sans toucher aux trois autres projets.

---

## Démarrage rapide

### Prérequis
- Visual Studio 2022 ou VS Code + extension C#
- .NET 8 SDK

### Lancement

```bash
# Ouvrir BibliothequeApp.sln dans Visual Studio
# Définir Bibliotheque.Console comme projet de démarrage (clic droit → Définir comme projet de démarrage)
# Appuyer sur F5

# OU depuis le terminal :
cd Bibliotheque.Console
dotnet run
```

La base de données SQLite (`bibliotheque.db`) est créée automatiquement
au premier démarrage avec des données de test.

### Activer les exercices LINQ

Dans `Bibliotheque.Console/Program.cs`, décommenter ces lignes :

```csharp
ExercicesLinq exercices = new ExercicesLinq(contexte);
ExercicesRunner.ExecuterTous(exercices);
return;
```

---

## Concepts couverts

| Concept | Où l'observer |
|---|---|
| Classe abstraite | `Personne` dans `Modeles/Models/Personne.cs` |
| Héritage | `Membre : Personne`, `Bibliothecaire : Personne` |
| Polymorphisme | `ObtenirRole()` redéfinie dans chaque sous-classe |
| Encapsulation | `NombreEmpruntsMaximum { get; private set; }` |
| Interface générique | `IRepository<T>` dans `Donnees/Interfaces/IRepositories.cs` |
| Classe générique abstraite | `RepositoryBase<T>` dans `Donnees/Repositories/` |
| Patron Repository | `LivreRepository`, `MembreRepository`, etc. |
| Injection de dépendances (manuelle) | `BibliothequeService` reçoit les repos en paramètre |
| EF Core + SQLite | `BibliothequeContext`, `EnsureCreated()` |
| Relations EF Core (1-N) | `HasOne / WithMany` dans `OnModelCreating` |
| LINQ — Where, OrderBy | Repositories et méthodes de menu |
| LINQ — GroupBy | Rapports dans `BibliothequeService` |
| LINQ — Join, Union, Except | Exercices 7, 6, 8 |
| LINQ — Skip, Take | Exercice 9 — pagination |
| LINQ — Sum, Average, Count | Exercices 3, 4, 5, 10 |
| Enum | `TypeMembre`, `StatutEmprunt` |
| Propriété calculée | `EstDisponible`, `EstEnRetard`, `NomComplet` |
| Tuple nommé | `(bool Succes, string Message)` comme type de retour |
| HashSet | Recherche rapide d'IDs (solutions ex. 7 et 8) |

---

## Exercices LINQ (fichier ExercicesLinq.cs)

| # | Exercice | Opérateurs |
|---|---|---|
| 1 | Livres publiés après une année | `Where`, `OrderBy`, `ThenBy` |
| 2 | Membres inscrits depuis < 6 mois | `Where`, `OrderByDescending` |
| 3 | Valeur totale du catalogue | `Sum` |
| 4 | Auteur le plus productif | `GroupBy`, `OrderByDescending`, `FirstOrDefault` |
| 5 | Moyenne d'emprunts par membre | `GroupBy`, `Select`, `Average` |
| 6 | Livres Romans ou SF disponibles | `Where`, `Union`, `OrderBy` |
| 7 | Membres ayant emprunté un livre | `Where`, `Join`, `Distinct` |
| 8 | Catégories sans aucun emprunt | `Select`, `Where` + logique Except |
| 9 | Pagination (page N) | `Skip`, `Take` |
| 10 | Rapport des pénalités de retard | `Where`, `GroupBy`, calcul pas à pas |

---

## Données de test incluses

- **7** catégories : Roman, Science-Fiction, Informatique, Histoire, Science, Philosophie, Policier
- **10** auteurs : Orwell, Tolkien, Asimov, Martin, Hawking, Camus, Christie, Hugo, Descartes, Feynman
- **17** livres avec ISBN, prix, exemplaires
- **10** membres (Standard, Premium, Étudiant, Enseignant)
- **14** emprunts : actifs (7), en retard (3), retournés (4) — prêts pour les requêtes LINQ

---

## ══════════════════════════════════════════════════════════════
## TRAVAUX PRATIQUES ÉTUDIANTS
## ══════════════════════════════════════════════════════════════

---

### PARTIE A — Nouvelles fonctionnalités à implémenter

Chaque fonctionnalité suit le même patron que le code existant :
`Interface → Repository → Service (si logique métier) → Menu`.

---

#### TP-A1 : Ajouter un nouveau membre

**Fichier à modifier :** `Bibliotheque.Console/Menus/MenuPrincipal.cs`

Ce que vous devez faire :
1. Ajouter l'option `"4. Ajouter un nouveau membre"` dans `MenuMembres()`
2. Créer une méthode privée `AjouterNouveauMembre()`
3. La méthode doit demander : nom, prénom, e-mail, type de membre
4. Valider que l'e-mail n'est pas vide avant de créer le membre
5. Appeler `_membreRepo.Ajouter(membre)` et afficher un message de succès

Exemple de résultat attendu :
```
  Nom    : Tremblay
  Prénom : Luc
  E-mail : luc.tremblay@email.com
  Type (1=Standard 2=Étudiant 3=Premium 4=Enseignant) : 2
  ✓  Membre créé : MBR-20241015-4823
```

---

#### TP-A2 : Ajouter un nouveau livre

**Fichier à modifier :** `Bibliotheque.Console/Menus/MenuPrincipal.cs`

Ce que vous devez faire :
1. Ajouter l'option `"6. Ajouter un nouveau livre"` dans `MenuLivres()`
2. Créer une méthode privée `AjouterNouveauLivre()`
3. Afficher la liste des auteurs et demander un numéro
4. Afficher la liste des catégories et demander un numéro
5. Demander : titre, ISBN, année, prix, nombre d'exemplaires
6. Créer et sauvegarder le livre avec `_livreRepo.Ajouter(livre)`

---

#### TP-A3 : Historique des emprunts d'un membre

**Fichier à modifier :** `Bibliotheque.Console/Menus/MenuPrincipal.cs`

Ce que vous devez faire :
1. Ajouter l'option `"4. Historique d'un membre"` dans `MenuMembres()`
2. Créer une méthode `HistoriqueUnMembre()`
3. Demander l'ID du membre et appeler `_empruntRepo.ObtenirParMembre(idMembre)`
4. Afficher tous les emprunts avec `ConsoleHelper.AfficherEmprunt()`
5. Afficher en résumé : total, retournés, en cours, pénalités totales

---

#### TP-A4 : Exporter le rapport des retards en CSV

**Fichier à créer :** `Bibliotheque.Console/Utils/ExporteurCsv.cs`

Ce que vous devez faire :
1. Créer une classe statique `ExporteurCsv` avec une méthode :
   ```csharp
   public static void ExporterRetards(List<RapportRetard> rapport, string cheminFichier)
   ```
2. Écrire un fichier texte avec une ligne d'en-tête puis une ligne par retard :
   ```
   Membre,Livre,JoursRetard,Penalite
   Samuel Gagnon,La Ferme des animaux,16,4.00
   ```
3. Utiliser `File.WriteAllLines()` ou `StreamWriter`
4. Ajouter l'option dans `MenuRapports()` pour déclencher l'export
5. Afficher le chemin du fichier créé avec `ConsoleHelper.Succes()`

---

#### TP-A5 : Recherche avancée de livres (filtres combinés)

**Fichiers à modifier :**
- `Bibliotheque.Donnees/Interfaces/IRepositories.cs`
- `Bibliotheque.Donnees/Repositories/LivreRepositories.cs`
- `Bibliotheque.Console/Menus/MenuPrincipal.cs`

Ce que vous devez faire :
1. Ajouter dans `ILivreRepository` :
   ```csharp
   List<Livre> RechercherAvecFiltres(string? motCle, int? anneeMin, int? anneeMax, int? categorieId);
   ```
2. Implémenter dans `LivreRepository` en appliquant chaque filtre seulement
   si le paramètre n'est pas null
3. Ajouter l'option `"7. Recherche avancée"` dans le menu Livres
4. Laisser l'utilisateur vider chaque filtre (appuyer Entrée = ignorer)

---

### PARTIE B — Réusinage (Refactoring)

---

#### TP-B1 : Extraire les sous-menus en classes séparées

**Contexte :** `MenuPrincipal.cs` contient trop de responsabilités.
Le principe de responsabilité unique dit qu'une classe ne devrait faire qu'une chose.

Ce que vous devez faire :
1. Créer trois nouvelles classes dans `Bibliotheque.Console/Menus/` :
   - `MenuLivres.cs` — contient toutes les méthodes liées aux livres
   - `MenuMembres.cs` — contient toutes les méthodes liées aux membres
   - `MenuEmprunts.cs` — contient toutes les méthodes liées aux emprunts
2. Chaque classe reçoit dans son constructeur seulement les dépendances
   dont elle a besoin (pas toutes les dépendances de MenuPrincipal)
3. `MenuPrincipal` crée ces trois objets et leur délègue les appels

Avant (dans MenuPrincipal) :
```csharp
case "1": MenuLivres(); break;   // Appelle une méthode privée dans la même classe
```

Après (dans MenuPrincipal) :
```csharp
case "1": _menuLivres.Afficher(); break;  // Délègue à un objet séparé
```

---

#### TP-B2 : Créer une classe de base abstraite MenuBase

**Contexte :** Les trois sous-menus créés en B1 ont exactement la même structure :
boucle while, affichage du titre, lecture du choix, switch.

Ce que vous devez faire :
1. Créer `Bibliotheque.Console/Menus/MenuBase.cs` :
   ```csharp
   public abstract class MenuBase
   {
       // Méthode concrète : gère la boucle et lit le choix de l'utilisateur
       public void Afficher()
       {
           bool continuer = true;
           while (continuer)
           {
               ConsoleHelper.Titre(ObtenirTitre());
               AfficherOptions();
               string choix = ConsoleHelper.LireTexte("Votre choix");
               continuer = TraiterChoix(choix);
           }
       }

       // Méthodes abstraites : chaque sous-menu les implémente à sa façon
       protected abstract string ObtenirTitre();
       protected abstract void   AfficherOptions();
       protected abstract bool   TraiterChoix(string choix); // false = retour au menu parent
   }
   ```
2. Faire hériter `MenuLivres`, `MenuMembres`, `MenuEmprunts` de `MenuBase`
3. Implémenter les trois méthodes abstraites dans chaque sous-classe

---

#### TP-B3 : Remplacer les chaînes magiques par des constantes

**Contexte :** Des chaînes comme `"Roman"`, `"Science-Fiction"`, `"Aucun résultat."`
sont répétées à plusieurs endroits. Si on les change, on risque d'en oublier.

Ce que vous devez faire :
1. Créer `Bibliotheque.Console/Utils/Constantes.cs` :
   ```csharp
   public static class Constantes
   {
       public static class Categories
       {
           public const string Roman          = "Roman";
           public const string ScienceFiction = "Science-Fiction";
           public const string Informatique   = "Informatique";
           public const string Histoire       = "Histoire";
           public const string Science        = "Science";
           public const string Philosophie    = "Philosophie";
           public const string Policier       = "Policier";
       }

       public static class Messages
       {
           public const string AucunResultat  = "Aucun résultat.";
           public const string AucunEmprunt   = "Aucun emprunt en cours.";
           public const string AucunRetard    = "Aucun emprunt en retard !";
       }
   }
   ```
2. Faire une recherche globale (`Ctrl+Shift+F`) pour trouver toutes
   les occurrences des chaînes à remplacer
3. Remplacer par `Constantes.Categories.Roman`, etc.

---

### Critères d'évaluation suggérés

| Critère | Description |
|---|---|
| **Fonctionnement** | La fonctionnalité fonctionne sans erreur |
| **Respect du patron** | Ajout dans l'interface ET le repository ET le service si nécessaire |
| **Lisibilité** | Noms de variables clairs, commentaires pertinents |
| **Cas limites** | Saisie invalide, liste vide, ID inexistant : tous gérés proprement |
| **Cohérence** | Le style suit le code existant (ConsoleHelper, messages, etc.) |
