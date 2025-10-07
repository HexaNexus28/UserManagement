using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Roles")]
    public class Role
    {
        [Key]

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [Column(TypeName = "nvarchar(30)")]
        public string Name  { get; set; } = string.Empty;


        [Column(TypeName = "nvarchar(100)")]
        public string? Description { get; set; } =   string.Empty ;

        public DateTime CreatedAt { get; set; }
        public virtual ICollection<User> Users { get; set; } = [];
    }
}
