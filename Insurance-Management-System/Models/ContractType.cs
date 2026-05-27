
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project_Stage.Models
{
    [Table("contract_type")]
    public class ContractType
    {
        public ContractType()
        {
            Contrats = new List<Contrat>();
        }

        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string? Notes { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public decimal Montant { get; set; }

        public ICollection<Contrat> Contrats { get; set; }
    }
}
