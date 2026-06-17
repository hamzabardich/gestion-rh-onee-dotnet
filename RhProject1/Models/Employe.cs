using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhProject1.Models
{
    [Table("Employes")]
    public class Employe
    {
        [Key]
        public int Id { get; set; }  

        [Required, MaxLength(100)]
        public string Nom { get; set; } = default!;

        [Required, MaxLength(100)]
        public string Prenom { get; set; } = default!;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = default!;

        [Phone, MaxLength(20)]
        public string? Telephone { get; set; }

        [Required, MaxLength(100)]
        public string Poste { get; set; } = default!;

        [MaxLength(100)]
        public string? Departement { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateEmbauche { get; set; } = DateTime.UtcNow;

        [MaxLength(200)]
        public string? Adresse { get; set; }

        [MaxLength(100)]
        public string? Ville { get; set; }

        [MaxLength(100)]
        public string? Pays { get; set; }

        public bool EstActif { get; set; } = true;
    }
}
