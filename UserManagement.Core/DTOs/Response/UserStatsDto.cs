using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Core.DTOs.Response
{
    public class UserStatsDto
    {
        public int TotalLogins { get; set; }
        public int TotalActions { get; set; }
        public DateTime? LastActivityAt { get; set; }



    }
}
