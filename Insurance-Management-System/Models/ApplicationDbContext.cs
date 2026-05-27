using Microsoft.EntityFrameworkCore;


namespace Project_Stage.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> users { get; set; }
        public DbSet<Contrat> contrats { get; set; }
        public DbSet<ContractType> ContractTypes { get; set; }
        public DbSet<RendezVous> RendezVous { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<Message> Messages { get; set; }

        public DbSet<Sinistre> Sinistres { get; set; }
        public DbSet<TypeSinistre> TypeSinistres { get; set; }
        public DbSet<CommentaireSinistre> CommentairesSinistre { get; set; }

        public DbSet<Paiement> Paiements { get; set; }

    }
}