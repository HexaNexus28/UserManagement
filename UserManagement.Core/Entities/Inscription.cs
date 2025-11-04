using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    [Table("Inscriptions")]
    //Partie de Pierre
    public class Inscription
    {
        [Required]
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateInscription { get; set; }

        [StringLength(100)]
        public string Statut {  get; set; } = string.Empty;

        [Required]
        public int NombresPlaces { get; set; }

        [Required]
        public float MontantPaye {  get; set; }

        public bool Confirmation { get; set; }

        [Required]
        public int? EvenementId { get; set; }

        [ForeignKey(nameof(EvenementId))]
        public virtual Evenement? Evenement { get; set; }

        
        [Required]
        public int? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        public virtual ICollection<Billet> Billets { get; set; } = [];



    }
}
