namespace Project_Stage.Models
{
    public class Paiement
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime DatePaiement { get; set; }
        public decimal Montant { get; set; }    

    }
}
