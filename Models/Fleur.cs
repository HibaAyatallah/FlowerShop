using System.ComponentModel.DataAnnotations;

namespace FleurShop.Models
{
    public class Fleur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0.01, 10000.00, ErrorMessage = "Le prix doit être entre 0.01 et 10000")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La catégorie est requise")]
        [StringLength(50)]
        public string Categorie { get; set; } = string.Empty;

        [Range(0, 1000, ErrorMessage = "Le stock doit être entre 0 et 1000")]
        public int Stock { get; set; }

        [StringLength(200)]
        public string? ImageUrl { get; set; }

        public bool Disponible { get; set; } = true;

        public DateTime DateAjout { get; set; } = DateTime.Now;
    }
}
