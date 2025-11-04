using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.DTOs.Request
{
    public class CreateInscriptionDto
    {
        //Partie Pierre 
       

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateInscription { get; set; }

        [StringLength(100,ErrorMessage = "the statut must not over 100 caracters")]
        public string Statut { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number of Places not added ")]
        public int NombresPlaces { get; set; }

        [Required(ErrorMessage = "Price must be added")]
        public float MontantPaye { get; set; }

        public bool Confirmation { get; set; }

        [Required]
        public int? EvenementId { get; set; }

        [Required]
        public int? UserId { get; set; }
 
    }
}
