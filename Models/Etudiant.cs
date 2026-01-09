using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InscriptionApp.Models
{
    public class Etudiant
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le matricule est requis")]
        [StringLength(50, ErrorMessage = "Le matricule ne peut pas dépasser 50 caractères")]
        public string Matricule { get; set; }

        [Required(ErrorMessage = "Le nom est requis")]
        [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères")]
        public string Nom { get; set; }

        [Required(ErrorMessage = "Le prénom est requis")]
        [StringLength(100, ErrorMessage = "Le prénom ne peut pas dépasser 100 caractères")]
        public string Prenom { get; set; }

        public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
