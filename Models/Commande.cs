using System.ComponentModel.DataAnnotations;

namespace FleurShop.Models
{
    public class Commande
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du client est requis")]
        [StringLength(100)]
        public string NomClient { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est requis")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse de livraison est requise")]
        [StringLength(200)]
        public string AdresseLivraison { get; set; } = string.Empty;

        public decimal MontantTotal { get; set; }

        public DateTime DateCommande { get; set; } = DateTime.Now;

        public string Statut { get; set; } = "En attente";

        public List<CommandeItem> Items { get; set; } = new List<CommandeItem>();
    }

    public class CommandeItem
    {
        public int Id { get; set; }

        public int CommandeId { get; set; }

        public int FleurId { get; set; }

        public Fleur? Fleur { get; set; }

        public int Quantite { get; set; }

        public decimal PrixUnitaire { get; set; }

        public decimal SousTotal => Quantite * PrixUnitaire;
    }
}
