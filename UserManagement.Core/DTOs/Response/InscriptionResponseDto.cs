using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.DTOs.Response
{
    public class InscriptionResponseDto
    {

        public DateTime DateInscription { get; set; }

        public string Statut { get; set; } = string.Empty;

        
        public int NombresPlaces { get; set; }

       
        public float MontanPaye { get; set; }

        public bool Confirmation { get; set; }

      
        public  Evenement? Category { get; set; }

        public  User? User { get; set; }

        public List<Billet>? Billets { get; set; } = [];
    }
}
