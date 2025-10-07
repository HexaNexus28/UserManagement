using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.Entities
{
    [Table("Products")]
    public class Product
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [Required(ErrorMessage = "The Product name is required")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Name { get; set; } = string.Empty;

     
      
        [StringLength(50, MinimumLength = 3)]
        [Column(TypeName = "nvarchar(50)")]
        public string Description{ get; set; } = string.Empty;

        [Required]
        public float Price { get; set; }

        
        public DateTime ExpiresIn { get; set; }
      
        [Required] 
        public int CategoryId { get; set; }


        [ForeignKey("CategoryId")]
        [Required]
        public virtual Category Category { get; set; } = null!;

        
    }
}
