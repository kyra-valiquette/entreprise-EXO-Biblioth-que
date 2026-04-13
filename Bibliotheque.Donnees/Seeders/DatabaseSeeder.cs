using Bibliotheque.Donnees.Data;
using Bibliotheque.Modeles.Models;

namespace Bibliotheque.Donnees.Seeders;

/// <summary>
/// Insère des données réalistes au premier démarrage de l'application.
/// Si la base de données contient déjà des données, cette méthode ne fait rien.
/// </summary>
public static class DatabaseSeeder
{
    public static void Initialiser(BibliothequeContext contexte)
    {
        // Si des catégories existent déjà, on ne réinsère rien
        if (contexte.Categories.Any())
            return;

        // ── Étape 1 : Catégories ───────────────────────────────────────
        List<Categorie> categories = new List<Categorie>
        {
            new Categorie("Roman",           "Fiction narrative longue"),
            new Categorie("Science-Fiction", "Littérature spéculative"),
            new Categorie("Informatique",    "Programmation et technologies"),
            new Categorie("Histoire",        "Faits historiques et biographies"),
            new Categorie("Science",         "Sciences naturelles et exactes"),
            new Categorie("Philosophie",     "Pensée et réflexion"),
            new Categorie("Policier",        "Enquêtes et thrillers"),
        };
        contexte.Categories.AddRange(categories);
        contexte.SaveChanges();

        // ── Étape 2 : Auteurs ──────────────────────────────────────────
        List<Auteur> auteurs = new List<Auteur>
        {
            new Auteur("Orwell",    "George",    "Britannique", 1903),
            new Auteur("Tolkien",   "J.R.R.",    "Britannique", 1892),
            new Auteur("Asimov",    "Isaac",     "Américain",   1920),
            new Auteur("Martin",    "Robert C.", "Américain",   1952),
            new Auteur("Hawking",   "Stephen",   "Britannique", 1942),
            new Auteur("Camus",     "Albert",    "Français",    1913),
            new Auteur("Christie",  "Agatha",    "Britannique", 1890),
            new Auteur("Hugo",      "Victor",    "Français",    1802),
            new Auteur("Descartes", "René",      "Français",    1596),
            new Auteur("Feynman",   "Richard",   "Américain",   1918),
        };
        contexte.Auteurs.AddRange(auteurs);
        contexte.SaveChanges();

        // Raccourcis pour la lisibilité
        Categorie roman    = categories[0];
        Categorie scifi    = categories[1];
        Categorie info     = categories[2];
        Categorie science  = categories[4];
        Categorie philo    = categories[5];
        Categorie policier = categories[6];

        // ── Étape 3 : Livres ───────────────────────────────────────────
        List<Livre> livres = new List<Livre>
        {
            new Livre("1984",                         "978-0451524935", 1949, auteurs[0].Id, roman.Id,    18.99m, 4),
            new Livre("La Ferme des animaux",         "978-0451526342", 1945, auteurs[0].Id, roman.Id,    14.99m, 3),
            new Livre("Le Seigneur des Anneaux",      "978-0261102385", 1954, auteurs[1].Id, roman.Id,    34.99m, 2),
            new Livre("Le Hobbit",                    "978-0261103344", 1937, auteurs[1].Id, roman.Id,    16.99m, 5),
            new Livre("Fondation",                    "978-0553293357", 1951, auteurs[2].Id, scifi.Id,    19.99m, 3),
            new Livre("Je suis un robot",             "978-0553294385", 1950, auteurs[2].Id, scifi.Id,    17.99m, 2),
            new Livre("Clean Code",                   "978-0132350884", 2008, auteurs[3].Id, info.Id,     49.99m, 3),
            new Livre("The Pragmatic Programmer",     "978-0135957059", 2019, auteurs[3].Id, info.Id,     54.99m, 2),
            new Livre("Une brève histoire du temps",  "978-0553380163", 1988, auteurs[4].Id, science.Id,  22.99m, 3),
            new Livre("L'Étranger",                   "978-2070360024", 1942, auteurs[5].Id, roman.Id,    12.99m, 4),
            new Livre("La Peste",                     "978-2070360031", 1947, auteurs[5].Id, roman.Id,    13.99m, 3),
            new Livre("Dix Petits Nègres",            "978-2253003656", 1939, auteurs[6].Id, policier.Id, 11.99m, 4),
            new Livre("Le Meurtre de Roger Ackroyd",  "978-2253004264", 1926, auteurs[6].Id, policier.Id, 11.99m, 3),
            new Livre("Les Misérables",               "978-2070409228", 1862, auteurs[7].Id, roman.Id,    24.99m, 2),
            new Livre("Notre-Dame de Paris",          "978-2070409235", 1831, auteurs[7].Id, roman.Id,    18.99m, 3),
            new Livre("Méditations",                  "978-2081202788", 1641, auteurs[8].Id, philo.Id,    14.99m, 2),
            new Livre("La Nature des lois physiques", "978-0140175059", 1965, auteurs[9].Id, science.Id,  19.99m, 2),
        };
        contexte.Livres.AddRange(livres);
        contexte.SaveChanges();

        // ── Étape 4 : Membres ──────────────────────────────────────────
        List<Membre> membres = new List<Membre>
        {
            new Membre("Tremblay", "Alexia",   "alexia.tremblay@email.com",   TypeMembre.Etudiant),
            new Membre("Gagnon",   "Samuel",   "samuel.gagnon@email.com",     TypeMembre.Standard),
            new Membre("Bouchard", "Émilie",   "emilie.bouchard@email.com",   TypeMembre.Premium),
            new Membre("Roy",      "Mathieu",  "mathieu.roy@email.com",       TypeMembre.Enseignant),
            new Membre("Côté",     "Sophie",   "sophie.cote@email.com",       TypeMembre.Etudiant),
            new Membre("Lavoie",   "Antoine",  "antoine.lavoie@email.com",    TypeMembre.Standard),
            new Membre("Fortin",   "Camille",  "camille.fortin@email.com",    TypeMembre.Premium),
            new Membre("Gauthier", "Félix",    "felix.gauthier@email.com",    TypeMembre.Etudiant),
            new Membre("Morin",    "Jade",     "jade.morin@email.com",        TypeMembre.Standard),
            new Membre("Landry",   "William",  "william.landry@email.com",    TypeMembre.Enseignant),
        };
        contexte.Membres.AddRange(membres);
        contexte.SaveChanges();

        // ── Étape 5 : Emprunts ─────────────────────────────────────────
        DateTime maintenant = DateTime.Now;

        List<Emprunt> emprunts = new List<Emprunt>
        {
            // Emprunts actifs (retour dans le futur)
            new Emprunt(membres[0].Id, livres[0].Id, 14) { DateEmprunt = maintenant.AddDays(-5)  },
            new Emprunt(membres[0].Id, livres[4].Id, 14) { DateEmprunt = maintenant.AddDays(-3)  },
            new Emprunt(membres[1].Id, livres[6].Id, 21) { DateEmprunt = maintenant.AddDays(-10) },
            new Emprunt(membres[2].Id, livres[2].Id, 14) { DateEmprunt = maintenant.AddDays(-1)  },
            new Emprunt(membres[3].Id, livres[7].Id, 30) { DateEmprunt = maintenant.AddDays(-7)  },
            new Emprunt(membres[4].Id, livres[9].Id, 14) { DateEmprunt = maintenant.AddDays(-2)  },
            new Emprunt(membres[6].Id, livres[11].Id, 14){ DateEmprunt = maintenant.AddDays(-4)  },

            // Emprunts en retard (date de retour dépassée, statut toujours EnCours)
            new Emprunt(membres[1].Id, livres[1].Id,  14)
            {
                DateEmprunt      = maintenant.AddDays(-30),
                DateRetourPrevue = maintenant.AddDays(-16)
            },
            new Emprunt(membres[5].Id, livres[10].Id, 14)
            {
                DateEmprunt      = maintenant.AddDays(-25),
                DateRetourPrevue = maintenant.AddDays(-11)
            },
            new Emprunt(membres[8].Id, livres[3].Id,  14)
            {
                DateEmprunt      = maintenant.AddDays(-20),
                DateRetourPrevue = maintenant.AddDays(-6)
            },

            // Emprunts retournés (historique)
            new Emprunt(membres[0].Id, livres[9].Id, 14)
            {
                DateEmprunt           = maintenant.AddDays(-60),
                DateRetourPrevue      = maintenant.AddDays(-46),
                DateRetourEffective   = maintenant.AddDays(-47),
                Statut                = StatutEmprunt.Retourne
            },
            new Emprunt(membres[2].Id, livres[6].Id, 14)
            {
                DateEmprunt           = maintenant.AddDays(-45),
                DateRetourPrevue      = maintenant.AddDays(-31),
                DateRetourEffective   = maintenant.AddDays(-32),
                Statut                = StatutEmprunt.Retourne
            },
            new Emprunt(membres[3].Id, livres[0].Id, 14)
            {
                DateEmprunt           = maintenant.AddDays(-90),
                DateRetourPrevue      = maintenant.AddDays(-76),
                DateRetourEffective   = maintenant.AddDays(-75),
                Statut                = StatutEmprunt.Retourne
            },
            new Emprunt(membres[7].Id, livres[4].Id, 14)
            {
                DateEmprunt           = maintenant.AddDays(-30),
                DateRetourPrevue      = maintenant.AddDays(-16),
                DateRetourEffective   = maintenant.AddDays(-14),
                Statut                = StatutEmprunt.Retourne
            },
        };

        // Ajuster ExemplairesDisponibles selon les emprunts actifs créés
        List<Emprunt> empruntsActifs = emprunts
            .Where(e => e.Statut == StatutEmprunt.EnCours)
            .ToList();

        foreach (Emprunt emprunt in empruntsActifs)
        {
            Livre? livre = livres.FirstOrDefault(l => l.Id == emprunt.LivreId);
            if (livre != null && livre.ExemplairesDisponibles > 0)
                livre.ExemplairesDisponibles--;
        }

        contexte.Emprunts.AddRange(emprunts);
        contexte.Livres.UpdateRange(livres);
        contexte.SaveChanges();
    }
}
