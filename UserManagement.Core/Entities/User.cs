using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserManagement.Core.Entities
{
    [Table("Users")]
    public class User

    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        [Required(ErrorMessage="Username is required")]
        [StringLength(50, MinimumLength = 3)]
        [Column(TypeName ="nvarchar(50)")]
        public string Username { get; set; }=string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email not valid")]
        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string? PasswordHash { get; set; } = string.Empty;
        [StringLength(50, MinimumLength = 3)]
        [Column(TypeName = "nvarchar(50)")]
        public string LastName { get; set; } = string.Empty;
        [StringLength(50, MinimumLength = 3)]
        [Column(TypeName = "nvarchar(100)")]
        public string FirstName { get; set; } = string.Empty;


        [Phone]
        [StringLength(50)]
        public string? PhoneNumber {  get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        [Required]
        public int RoleId { get; set; }
     
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; } = null!;
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = [];

    }
}
