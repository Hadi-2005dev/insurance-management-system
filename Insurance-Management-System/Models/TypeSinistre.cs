
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Stage.Models
{
    [Table("TypeSinistre")]
    public class TypeSinistre
    {
        public int Id { get; set; }
        public string Libelle { get; set; } 

        public ICollection<Sinistre> Sinistres { get; set; }
    }
}
