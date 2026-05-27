using System.ComponentModel.DataAnnotations;

namespace Project_Stage.Models
{
    public class UserEditViewModel
    {

        public int Id { get; set; }


        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le rôle est requis.")]
        public int? RoleId { get; set; }

        public List<Role>? AvailableRoles { get; set; }

 
        public string? Adresse { get; set; }

        [RegularExpression(@"^(01|03|70|71|76|78|79|81)(\s?\d){6}$",
            ErrorMessage = "Le numéro doit être un numéro libanais valide à 8 chiffres, avec ou sans espaces.")]
        public string? Telephone { get; set; }

        public DateTime? DateNaissance { get; set; }


    }
}
