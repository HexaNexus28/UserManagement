using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Sessions")]
    public class UserSession
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
      


       
      [StringLength(50)]
        public string Token { get; set; } = string.Empty;


        public DateTime CreatedAt { get; set; }
        public DateTime ExpiredAt { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string IpAddress { get; set; } = string.Empty;
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

    }
}
