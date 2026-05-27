using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Stage.Models
{
    [Table("roles")]
    public class Role
    {
        public int Id { get; set; }
        public string Nom { get; set; }

        public ICollection<User> Users { get; set; }

    }
}
