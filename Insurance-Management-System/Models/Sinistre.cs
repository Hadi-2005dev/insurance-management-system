
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation; 





namespace Project_Stage.Models
{
    [Table("Sinistre")]
    public class Sinistre
    {
        [Key]
        public int Id { get; set; }



        [Required(ErrorMessage = "Le champs type sinistre est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un type de sinistre valide.")]
        public int? TypeSinistreId { get; set; }



        [ValidateNever]
        public TypeSinistre TypeSinistre { get; set; }



        [Required(ErrorMessage = "La date de l'événement est obligatoire.")]
        [DataType(DataType.Date)]
        public DateTime DateEvenement { get; set; }



        [Required(ErrorMessage = "Le lieu est obligatoire.")]
        [StringLength(255, ErrorMessage = "Le lieu ne peut pas dépasser 255 caractères.")]
        public string Lieu { get; set; }



        [Required(ErrorMessage = "La description est obligatoire.")]
        public string Description { get; set; }


        public string Statut { get; set; } = "En attente";

        public int ClientId { get; set; }

        [ValidateNever]
        public User Client { get; set; }



        [Required(ErrorMessage ="Le champs contrat est obligatoire.")]
        [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un contrat valide.")]
        public int ContratId { get; set; }

        [ValidateNever]
        public Contrat Contrat { get; set; }

        [ValidateNever]
        public string? CommentaireAdmin { get; set; }

        [ValidateNever]
        public ICollection<CommentaireSinistre> Commentaires { get; set; }
    }
}