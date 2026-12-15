using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AutoRent.Api.Models
{
    public class CategoryVoiture
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le libellé de la catégorie est obligatoire.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Le libellé doit contenir entre 2 et 50 caractères.")]
        [Display(Name = "Libellé de la catégorie")]
        public string Libelle { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "La description ne peut pas dépasser 250 caractères.")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        /// <summary>
        /// En API, l'image n'est pas téléversée : le client fournit directement son URL (ex : /images/categories/eco.jpg).
        /// (La propriété IFormFile ImageFile du TP 2 est donc supprimée.)
        /// </summary>
        [StringLength(300, ErrorMessage = "L'URL de l'image ne peut pas dépasser 300 caractères.")]
        [Display(Name = "URL de l'image")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Navigation inverse 1-N. [JsonIgnore] : la liste des voitures n'est ni renvoyée ni acceptée dans le JSON
        /// d'une catégorie (on passe par GET api/voitures/category/{id}). Cela évite aussi les boucles de sérialisation.
        /// </summary>
        [JsonIgnore]
        public ICollection<Voiture> Voitures { get; set; } = new List<Voiture>();
    }
}
