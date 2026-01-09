using System.Data.Entity;
using InscriptionApp.Models;

namespace InscriptionApp.Data
{
    public class InscriptionDbContext : DbContext
    {
        public InscriptionDbContext() : base("name=DefaultConnection")
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
        public DbSet<Classe> Classes { get; set; }
        public DbSet<AnnéeScolaire> AnnéeScolaires { get; set; }
        public DbSet<Inscription> Inscriptions { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration des relations
            modelBuilder.Entity<Inscription>()
                .HasRequired(i => i.Etudiant)
                .WithMany(e => e.Inscriptions)
                .HasForeignKey(i => i.EtudiantId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Inscription>()
                .HasRequired(i => i.Classe)
                .WithMany(c => c.Inscriptions)
                .HasForeignKey(i => i.ClasseId)
                .WillCascadeOnDelete(true);

            modelBuilder.Entity<Inscription>()
                .HasRequired(i => i.AnnéeScolaire)
                .WithMany(a => a.Inscriptions)
                .HasForeignKey(i => i.AnnéeScolaireId)
                .WillCascadeOnDelete(true);

            // Configuration des colonnes
            modelBuilder.Entity<Etudiant>()
                .Property(e => e.Matricule)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Etudiant>()
                .Property(e => e.Nom)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Etudiant>()
                .Property(e => e.Prenom)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Classe>()
                .Property(c => c.Code)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Classe>()
                .Property(c => c.Libelle)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<AnnéeScolaire>()
                .Property(a => a.Code)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<AnnéeScolaire>()
                .Property(a => a.Libelle)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Inscription>()
                .Property(i => i.Montant)
                .HasPrecision(10, 2);
        }
    }
}
