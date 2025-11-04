using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    [Table("Images")]
    public class Image
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        [Column("url")]
        public string Url { get; set; }

        [StringLength(50)]
        [Column("nom")]
        public string Nom { get; set; }

        [StringLength(500)]
        [Column("description")]
        public string Description { get; set; }

        [Column("date_upload")]
        public DateTime DateUpload { get; set; } = DateTime.UtcNow;

        [Column("principale")]
        public bool Principale { get; set; }


        [Required]
        public int EvenementId { get; set; }
        [ForeignKey(nameof(EvenementId))]
        public virtual Evenement? Evenement { get; set; }
    }
}
