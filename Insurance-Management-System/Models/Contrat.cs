using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Project_Stage.Models
{
    [Table("contrats")]
    public class Contrat
    {
 

        [Key]
        public int Id { get; set; }

        public string Description { get; set; } 

        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime DateFin { get; set; }

        public double DureeEnAnnees()
        {
            return (DateFin - DateDebut).TotalDays / 365.25;
        }

        public decimal Montant { get; set; }

        
        [Display(Name = "Utilisateur")]
        
        public int UserId { get; set; }


        [ForeignKey("UserId")]
        [ValidateNever]
        public User user { get; set; }

        public int contract_type_id { get; set; }

        [ForeignKey("contract_type_id")]
        [ValidateNever]
        public ContractType ContractType { get; set; } 


    }
}
