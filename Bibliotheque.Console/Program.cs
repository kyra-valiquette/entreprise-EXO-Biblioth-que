using Bibliotheque.Console.Exercices;
using Bibliotheque.Console.Menus;
using Bibliotheque.Console.Utils;
using Bibliotheque.Donnees.Data;
using Bibliotheque.Donnees.Repositories;
using Bibliotheque.Donnees.Seeders;
using Bibliotheque.Services;
using Microsoft.EntityFrameworkCore;

// ─────────────────────────────────────────────────────────────────────────────
//  POINT D'ENTRÉE DE L'APPLICATION
//
//  Ce fichier illustre la composition manuelle des dépendances :
//  on crée chaque objet à la main et on les passe aux classes qui en ont besoin.
//  C'est l'essence de l'injection de dépendances (sans conteneur IoC).
// ─────────────────────────────────────────────────────────────────────────────

// Encoder la console en UTF-8 pour afficher les accents correctement
System.Console.OutputEncoding = System.Text.Encoding.UTF8;

// ── Étape 1 : Configurer la connexion à la base de données SQLite ─────────────
DbContextOptions<BibliothequeContext> options =
    new DbContextOptionsBuilder<BibliothequeContext>()
        .UseSqlite("Data Source=bibliotheque.db")
        .Options;

// ── Étape 2 : Créer le contexte EF Core ───────────────────────────────────────
using BibliothequeContext contexte = new BibliothequeContext(options);

// Crée la base de données et les tables si elles n'existent pas encore
contexte.Database.EnsureCreated();

// ── Étape 3 : Insérer les données de départ (seulement si la BD est vide) ─────
DatabaseSeeder.Initialiser(contexte);

// ── Étape 4 : Instancier les repositories ────────────────────────────────────
// Chaque repository reçoit le contexte EF Core
LivreRepository     livreRepo     = new LivreRepository(contexte);
MembreRepository    membreRepo    = new MembreRepository(contexte);
EmpruntRepository   empruntRepo   = new EmpruntRepository(contexte);
AuteurRepository    auteurRepo    = new AuteurRepository(contexte);
CategorieRepository categorieRepo = new CategorieRepository(contexte);

// ── Étape 5 : Instancier le service métier ────────────────────────────────────
// Le service reçoit les repositories dont il a besoin (injection de dépendances)
BibliothequeService service = new BibliothequeService(
    livreRepo,
    membreRepo,
    empruntRepo,
    auteurRepo,
    categorieRepo
);

// ─────────────────────────────────────────────────────────────────────────────
//  OPTION A : Lancer les exercices LINQ (décommenter pour activer)
// ─────────────────────────────────────────────────────────────────────────────
//
//ExercicesLinq exercices = new ExercicesLinq(contexte);
//ExercicesRunner.ExecuterTous(exercices);
//return; // Arrêter ici après les exercices

// ─────────────────────────────────────────────────────────────────────────────
//  OPTION B : Application complète (menu interactif)
// ─────────────────────────────────────────────────────────────────────────────
MenuPrincipal menu = new MenuPrincipal(
    service,
    livreRepo,
    membreRepo,
    empruntRepo,
    auteurRepo
);

menu.Demarrer();
