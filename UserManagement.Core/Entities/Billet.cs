using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    [Table("Billets")]
    public class Billet
    {
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string CodeBillet {  get; set; } = string.Empty;

        public string TypeBillet { get; set; } = string.Empty;

        public float Prix { get; set; }

        public DateTime DateEmission { get; set; }

        public bool Used { get; set; }

        public string QrCode { get; set; } = string.Empty;

        [Required]
        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }


        [Required]
        public int? EvenementId { get; set; }

        [ForeignKey(nameof(EvenementId))]
        public virtual Evenement? Evenement { get; set; }


        [Required]
        public int? InscriptionId { get; set; }

        [ForeignKey(nameof(InscriptionId))]
        public virtual Inscription? Inscription { get; set; }
    }
}
