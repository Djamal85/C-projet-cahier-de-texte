using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class AnneeAcademique
    {
        [Key]
        public int IdAnneeAcademique { get; set; }

        [Required, MaxLength(10)]
        [Index("IX_LibelleAnneeAcademique", IsUnique = true)]
        public string LibelleAnneeAcademique { get; set; }

        [Required]
        [Index("IX_ValueAnneeAcademique", IsUnique = true)]
        public int ValueAnneeAcademique { get; set; } = DateTime.Now.Year;
    }
}
