using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace UserManagement.Core.DTOs.Request
{
    public class LoginRequestDto

    {
        [Required (ErrorMessage ="UserName or Email is required")]
        [StringLength(100,ErrorMessage ="Email or Username can not Exceed 100")]
        public string UserNameorEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required ")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 Character")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; } = false;
        public string? IpAdresss { get; set; }
    }
}
