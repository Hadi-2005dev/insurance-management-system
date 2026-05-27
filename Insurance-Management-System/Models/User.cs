using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Project_Stage.Models
{
    [Table("user")]
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(50, ErrorMessage = "Name can't be longer than 50 characters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email format.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(3, ErrorMessage = "Password must be at least 3 characters.")]
        public string Password { get; set; } 

        public string? Adresse { get; set; }

        [RegularExpression(@"^(01|03|70|71|76|78|79|81)(\s?\d){6}$", ErrorMessage = "Le numéro doit être un numéro libanais valide à 8 chiffres, avec ou sans espaces.")]
        public string Telephone { get; set; }

        public DateTime? DateNaissance { get; set; }

        public decimal Balance { get; set; }

        [ValidateNever]
        public virtual ICollection<Contrat> contrats { get; set; }

        [ValidateNever]
        public virtual ICollection<RendezVous> RendezVous { get; set; } 

        [Required(ErrorMessage = "Le rôle est requis.")]
        public int? RoleId { get; set; }

        [ForeignKey("RoleId")]
        [ValidateNever]
        public Role Role { get; set; } 

        
    }
}