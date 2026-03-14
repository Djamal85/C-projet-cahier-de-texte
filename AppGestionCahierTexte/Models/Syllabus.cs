using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppGestionCahierTexte.Models
{
    public class Syllabus
    {
        [Key]
        public int SyllabusId { get; set; }

        [Required, MaxLength(80)]
        public string LibelleSyllabus { get; set; }

        [Required, MaxLength(500)]
        public string DescriptionSyllabus { get; set; }

        public int? VolumeHoraireSyllabus { get; set; }

        [Required, MaxLength(20)]
        public string NiveauSyllabus { get; set; }

        public int? IdProfesseur { get; set; }

        [ForeignKey("IdProfesseur")]
        public virtual Professeur Professeur { get; set; }

        public int? IdMatiere { get; set; }

        [ForeignKey("IdMatiere")]
        public virtual Matiere Matiere { get; set; }

        public int? IdClasse { get; set; }

        [ForeignKey("IdClasse")]
        public virtual LaClasse Classe { get; set; }

        public virtual ICollection<DetailsSyllabus> DetailsSyllabus { get; set; }
    }
}
