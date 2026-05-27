using System.ComponentModel.DataAnnotations;

namespace Project_Stage.Models.ViewModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage ="Le champs fullname est obligatoire")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le champs email est obligatoire")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le champs telephone est obligatoire")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le champs password est obligatoire")]
        [DataType(DataType.Password)]
        public string password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le champs confirm password est obligatoire")]
        [DataType(DataType.Password)]
        [Compare("password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = string.Empty;


    }
}
