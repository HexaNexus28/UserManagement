using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();

        public string Initials => 
            $"{(FirstName.Length > 0 ? FirstName[0] :"")}" +
            $"{(LastName.Length > 0 ? LastName[0] : "")}".ToUpper();

        public string? PhoneNumber { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool? IsActive {  get; set; }
        public string RoleName{ get; set; } = string.Empty;
        public List<string> Permissions { get; set; } = [];
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? LastLogindAt { get; set; }
        public bool EmailVerified { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public UserStatsDto? Stats { get; set; }

    }
}
