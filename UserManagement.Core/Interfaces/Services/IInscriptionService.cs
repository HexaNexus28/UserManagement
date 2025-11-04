using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Interfaces.Services
{
    public interface IInscriptionService
    {
        Task<ApiResponse<IEnumerable<InscriptionResponseDto>>> GetAllAsync();
        Task<ApiResponse<InscriptionResponseDto>> GetByIdAsync(int id);
        Task<ApiResponse<CreateInscriptionDto>> CreateAsync(CreateInscriptionDto dto);
        Task<ApiResponse<UpdateInscriptionDto>> UpdateAsync(int id, UpdateInscriptionDto dto );
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}
