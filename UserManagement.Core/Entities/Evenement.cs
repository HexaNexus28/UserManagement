using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UserManagement.Core.Constants.ApiConstants;

namespace UserManagement.Core.Entities
{
    //Modifié pour être adapté au MLD actuel

    [Table("Evenements")]
    public  class Evenement
    {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]   
            public int Id { get; set; }

            [Required]
            [MaxLength(255)]
           
            public string Titre { get; set; } = string.Empty;


            [StringLength(100)]
             [Column(TypeName = "nvarchar(100)")]
            public string Description { get; set; } = string.Empty;


            [Required]
            [DataType(DataType.DateTime)]
            public DateTime DateDebut { get; set; }

            
            [DataType(DataType.DateTime)]
            public DateTime? DateFin { get; set; }

         
            public int? CapaciteMax { get; set; }

            public float? Prix { get; set; }


            [MaxLength(20)]
            public string Statut { get; set; } = string.Empty;


            [MaxLength(500)]
            [DataType(DataType.DateTime)]
            public DateTime DateCreation { get; set; }

            public bool Visible { get; set; }

            
            [Required]
            public int? AdressId { get; set; }

            [ForeignKey(nameof(AdressId))]
            public virtual  Adress? Adress { get; set; }


            [Required]
            public int? CategoryId { get; set; }

            [ForeignKey(nameof(CategoryId))]
            public virtual Category? Category { get; set; }

            [Required]
            public int? OrganisateurId { get; set; }

            [ForeignKey(nameof(OrganisateurId))]
            public virtual User? Organisateur { get; set; }

           
            public virtual ICollection<Inscription> Inscriptions { get; set; } = [];
            public virtual ICollection<Comment> Commentaires { get; set; } = [];

           
    }
}
