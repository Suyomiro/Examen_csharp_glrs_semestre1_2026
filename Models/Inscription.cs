using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InscriptionApp.Models
{
    public class Inscription
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La date est requise")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Le montant est requis")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être supérieur à 0")]
        public decimal Montant { get; set; }

        [Required(ErrorMessage = "Le statut est requis")]
        public Statut Statut { get; set; }

        // Clés étrangères
        [ForeignKey("Etudiant")]
        public int EtudiantId { get; set; }

        [ForeignKey("Classe")]
        public int ClasseId { get; set; }

        [ForeignKey("AnnéeScolaire")]
        public int AnnéeScolaireId { get; set; }

        // Propriétés de navigation
        public virtual Etudiant Etudiant { get; set; }
        public virtual Classe Classe { get; set; }
        public virtual AnnéeScolaire AnnéeScolaire { get; set; }
    }
}
