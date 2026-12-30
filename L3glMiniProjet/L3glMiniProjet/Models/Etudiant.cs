using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace L3glMiniProjet.Models
{
    public class Etudiant
    {
        //[Key]
        public int Id { get; set; }
        //[MaxLength(80), Required]
        public string Nom { get; set; } = string.Empty;
        //[MaxLength(80), Required]
        public string Prenom { get; set; } = string.Empty;
        //[MaxLength(80), Required,DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; }

        // Clé étrangère vers Filieres 
        public int FiliereId { get; set; }
        [ForeignKey("FiliereId")]
        public Filiere? Filiere { get; set; }
    }
}
