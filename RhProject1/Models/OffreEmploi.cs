using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhProject1.Models
{
    public class OffreEmploi
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string Titre { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Lieu { get; set; }

        [Required]
        [StringLength(50)]
        public string TypeContrat { get; set; }

        [Required]
        public DateTime DatePublication { get; set; } = DateTime.Now;

        public int? Salaire { get; set; }

        [Required]
        [StringLength(100)]
        public string NiveauEtude { get; set; }

        [Required]
        [StringLength(100)]
        public string Experience { get; set; }

        [Required]
        [StringLength(200)]
        public string Secteur { get; set; }

        public bool EstActive { get; set; } = true;

    }
}