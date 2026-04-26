using FleurShop.Data;
using FleurShop.Models;

namespace FleurShop.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Créer la base de données si elle n'existe pas
            context.Database.EnsureCreated();

            // Vérifier si la base de données contient déjà des données
            if (context.Fleurs.Any())
            {
                return; // La base de données a déjà été initialisée
            }

            // Ajouter des fleurs de test
            var fleurs = new Fleur[]
            {
                new Fleur
                {
                    Nom = "Rose Rouge",
                    Description = "Magnifique rose rouge symbolisant l'amour et la passion",
                    Prix = 3.50m,
                    Categorie = "Roses",
                    Stock = 50,
                    ImageUrl = "/images/rose-rouge.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Tulipe Jaune",
                    Description = "Tulipe jaune éclatante, parfaite pour égayer votre journée",
                    Prix = 2.75m,
                    Categorie = "Tulipes",
                    Stock = 40,
                    ImageUrl = "/images/tulipe-jaune.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Orchidée Blanche",
                    Description = "Orchidée blanche élégante et raffinée",
                    Prix = 15.99m,
                    Categorie = "Orchidées",
                    Stock = 20,
                    ImageUrl = "/images/orchidee-blanche.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Lys Oriental",
                    Description = "Lys oriental parfumé aux pétales délicats",
                    Prix = 8.50m,
                    Categorie = "Lys",
                    Stock = 30,
                    ImageUrl = "/images/lys-oriental.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Tournesol",
                    Description = "Grand tournesol lumineux apportant joie et chaleur",
                    Prix = 4.25m,
                    Categorie = "Tournesols",
                    Stock = 35,
                    ImageUrl = "/images/tournesol.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Pivoine Rose",
                    Description = "Pivoine rose délicate au parfum envoûtant",
                    Prix = 6.99m,
                    Categorie = "Pivoines",
                    Stock = 25,
                    ImageUrl = "/images/pivoine-rose.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Gerbera Orange",
                    Description = "Gerbera orange vif, symbole de joie et d'optimisme",
                    Prix = 3.25m,
                    Categorie = "Gerberas",
                    Stock = 45,
                    ImageUrl = "/images/gerbera-orange.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                },
                new Fleur
                {
                    Nom = "Iris Bleu",
                    Description = "Iris bleu majestueux, fleur de l'élégance",
                    Prix = 4.75m,
                    Categorie = "Iris",
                    Stock = 30,
                    ImageUrl = "/images/iris-bleu.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                }
            };

            context.Fleurs.AddRange(fleurs);
            context.SaveChanges();
        }
    }
}
