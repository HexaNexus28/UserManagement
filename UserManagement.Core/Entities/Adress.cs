using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    [Table("Adresses")]
    public class Adress
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id{ get; set; }


        [Required]
        [MaxLength(255)]
        public string Rue { get; set; } = string.Empty;


        [MaxLength(100)]
        public string Ville { get; set; } = string.Empty;

        
        [MaxLength(10)]
        public string CodePostal { get; set; } = string.Empty;

        
        [MaxLength(100)]
        public string Pays { get; set; } = string.Empty; 
        
        public float Latitude { get; set; }
        
        public float Longitude { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime DateCreation { get; set; }


        [Required]
        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }


        [Required]
        public int? EvenementId { get; set; }

        [ForeignKey(nameof(EvenementId))]
        public virtual Evenement? Evenement { get; set; }

       

    }
}
