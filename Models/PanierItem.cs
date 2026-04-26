using System.ComponentModel.DataAnnotations;

namespace FleurShop.Models
{
    public class PanierItem
    {
        public int Id { get; set; }

        [Required]
        public int FleurId { get; set; }

        public Fleur? Fleur { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "La quantité doit être entre 1 et 100")]
        public int Quantite { get; set; }

        public decimal PrixUnitaire { get; set; }

        public decimal SousTotal => Quantite * PrixUnitaire;

        public string SessionId { get; set; } = string.Empty;

        public DateTime DateAjout { get; set; } = DateTime.Now;
    }
}
