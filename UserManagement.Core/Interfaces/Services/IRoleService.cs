using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Interfaces.Services
{
    public interface IRoleService
    {
        /// <summary>
        /// Insère de nouveaux roles 
        /// </summary>

        Task<ApiResponse<RoleResponseDto>> CreateRole(RoleResponseDto dto);

        /// <summary>
        /// Recupère les roles
        /// </summary>

        Task<ApiResponse<IEnumerable<RoleResponseDto>>> GetRoles();

        Task<ApiResponse<RoleResponseDto>> GetRoleById(int id);
        Task<ApiResponse<bool>> DeleteRole(int roleId);
        


    }
}
