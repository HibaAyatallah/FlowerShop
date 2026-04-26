using Microsoft.EntityFrameworkCore;
using FleurShop.Models;

namespace FleurShop.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Fleur> Fleurs { get; set; }
        public DbSet<PanierItem> PanierItems { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<CommandeItem> CommandeItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des décimales pour les prix
            modelBuilder.Entity<Fleur>()
                .Property(f => f.Prix)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PanierItem>()
                .Property(p => p.PrixUnitaire)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Commande>()
                .Property(c => c.MontantTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CommandeItem>()
                .Property(ci => ci.PrixUnitaire)
                .HasPrecision(18, 2);

            // Données de test
            modelBuilder.Entity<Fleur>().HasData(
                new Fleur
                {
                    Id = 1,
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
                    Id = 2,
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
                    Id = 3,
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
                    Id = 4,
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
                    Id = 5,
                    Nom = "Tournesol",
                    Description = "Grand tournesol lumineux apportant joie et chaleur",
                    Prix = 4.25m,
                    Categorie = "Tournesols",
                    Stock = 35,
                    ImageUrl = "/images/tournesol.jpg",
                    Disponible = true,
                    DateAjout = DateTime.Now
                }
            );
        }
    }
}
