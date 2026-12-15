using AutoRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Api.Data
{
    /// <summary>
    /// Jeu de données de démonstration (3 catégories + 4 véhicules), exécuté uniquement si
    /// "Seed:DemoData" vaut true dans appsettings.json et si la base ne contient encore aucune catégorie.
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            var logger = services.GetRequiredService<ILogger<ApplicationDbContext>>();

            // Sans migration (Add-Migration non exécuté), les tables n'existent pas : on prévient clairement.
            if (!db.Database.GetMigrations().Any())
            {
                logger.LogWarning("Seed:DemoData ignoré : aucune migration trouvée. Exécutez Add-Migration InitialApiMigration puis Update-Database.");
                return;
            }

            db.Database.Migrate();
            if (db.CategoriesVoitures.Any())
            {
                return; // base déjà peuplée
            }

            var citadine = new CategoryVoiture { Libelle = "Citadine", Description = "Parfaite pour les déplacements urbains et les stationnements étroits.", ImageUrl = "/images/categories/citadine.jpg" };
            var berline = new CategoryVoiture { Libelle = "Berline", Description = "Confort optimal pour les longs trajets et voyages d'affaires.", ImageUrl = "/images/categories/berline.jpg" };
            var commerciale = new CategoryVoiture { Libelle = "Commerciale", Description = "Grand volume de chargement pour le transport professionnel de marchandises.", ImageUrl = "/images/categories/commerciale.jpg" };
            db.CategoriesVoitures.AddRange(citadine, berline, commerciale);
            db.SaveChanges(); // identifiants générés par SQL Server (IDENTITY)

            db.Voitures.AddRange(
                new Voiture { Marque = "Renault", Modele = "Clio 5", Matricule = "220-TN-1045", Annee = 2023, PrixJour = 85m, EstDisponible = true, CategoryVoitureId = citadine.Id },
                new Voiture { Marque = "Peugeot", Modele = "208", Matricule = "187-TN-3030", Annee = 2024, PrixJour = 95m, EstDisponible = false, CategoryVoitureId = citadine.Id },
                new Voiture { Marque = "Peugeot", Modele = "508 GT", Matricule = "220-TN-2020", Annee = 2023, PrixJour = 160m, EstDisponible = true, CategoryVoitureId = berline.Id },
                new Voiture { Marque = "Renault", Modele = "Kangoo", Matricule = "190-TN-4040", Annee = 2022, PrixJour = 110m, EstDisponible = true, CategoryVoitureId = commerciale.Id });
            db.SaveChanges();
        }
    }
}
