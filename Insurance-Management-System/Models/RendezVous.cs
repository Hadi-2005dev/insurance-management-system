using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Stage.Models
{
    [Table("rendezvous")]
    public class RendezVous
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La date et l'heure sont obligatoires.")]
        [Display(Name = "Date et Heure")]
        public DateTime DateHeure { get; set; }

        [StringLength(255, ErrorMessage = "La description ne peut pas dépasser 255 caractères.")]
        public string? Description { get; set; }

        [Required(ErrorMessage ="Type Rendez-Vous est obligatoire.")]
        public string? TypeRendezVous { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public string Statut { get; set; } = "En attente";

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        [ValidateNever]
        public virtual User? client { get; set; }
    }
}
