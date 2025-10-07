using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    public class LoginResponseDto
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }

public int ExpiresIn {  get; set; }
        public UserResponseDto User { get; set; } = null!;
        public bool IsFirstLogin { get; set; }
        public string? Message { get; set; }
        public List<string> RequiredActions { get; set; } = [];

    }
}
