using AutoRent.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoRent.Api.Data
{
    /// <summary>Contexte de données repris du TP 2 (deux tables : CategoriesVoitures et Voitures).</summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Table 1 : segments et catégories de véhicules
        public DbSet<CategoryVoiture> CategoriesVoitures { get; set; }

        // Table 2 : flotte de véhicules en location
        public DbSet<Voiture> Voitures { get; set; }
    }
}
