using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace L3glMiniProjet.Models
{
    public class Filiere
    {
        //[Key]
        public int Id { get; set; }
        //[MaxLength(80),Required]
        public string Nom { get; set; } = string.Empty;

        // Une filière contient plusieurs étudiants 
        public List<Etudiant> Etudiants { get; set; } = new();
    }
}
