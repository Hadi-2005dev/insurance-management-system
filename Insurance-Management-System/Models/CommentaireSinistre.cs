using System;
using System.ComponentModel.DataAnnotations.Schema;
using Project_Stage.Models;

namespace Project_Stage.Models
{
    [Table("CommentairesSinistre")]
    public class CommentaireSinistre
    {
        public int Id { get; set; }

        public int SinistreId { get; set; }
        public Sinistre Sinistre { get; set; }
        
        public int UserId { get; set; } 
        public User User { get; set; }

        public string Message { get; set; }
        public DateTime DateMessage { get; set; } = DateTime.Now;
    }
}