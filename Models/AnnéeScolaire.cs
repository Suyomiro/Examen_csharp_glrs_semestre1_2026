using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InscriptionApp.Models
{
    public class AnnéeScolaire
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est requis")]
        [StringLength(50, ErrorMessage = "Le code ne peut pas dépasser 50 caractères")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Le libellé est requis")]
        [StringLength(200, ErrorMessage = "Le libellé ne peut pas dépasser 200 caractères")]
        public string Libelle { get; set; }

        public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
