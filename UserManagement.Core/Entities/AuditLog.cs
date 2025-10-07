using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace UserManagement.Core.Entities
{
    [Table("Audilogs")]
    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Action {  get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string EntityName { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public int? UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public string OldValues = string.Empty;

        [Column(TypeName ="nvarchar(max")]
        public string NewValues = string.Empty;
        public DateTime Timestamp;

        [StringLength(50)]
        public string? IpAddress = string.Empty;

    }
}
