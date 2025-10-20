using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.Business.Services
{
    public class RoleService : IRoleService 
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RoleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }
        public async Task<ApiResponse<RoleResponseDto>> CreateRole(RoleResponseDto dto) {
            try
            {
                
                var role= _mapper.Map<Role>(dto);
                role.Id = dto.Id;
                role.Description = dto.Description;
                role.Name = dto.Name;
               
               await _unitOfWork.Roles.AddAsync(role);
               await _unitOfWork.SaveChangesAsync();

                return ApiResponse<RoleResponseDto>.SuccessResponse(dto, "Success");
                    
            }
            catch (Exception ex)
            {
                return ApiResponse<RoleResponseDto>.ErrorResponse(
                    "An error occurred while retrieving users", 500);
            }
           

        }
        public async Task<ApiResponse<IEnumerable<RoleResponseDto>>> GetRoles()
        {
            try
            {
                var roles = await _unitOfWork.Roles.GetAllAsync();
                var roleDtos = _mapper.Map< IEnumerable<RoleResponseDto>>(roles);

                return ApiResponse< IEnumerable<RoleResponseDto>>.SuccessResponse(roleDtos, "Success");

            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<RoleResponseDto>>.ErrorResponse(
                    "An error occurred while retrieving users", 500);
            }

        }
        public  async Task<ApiResponse<RoleResponseDto>> GetRoleById(int Id)
        {
            try
            {
                var roles = await _unitOfWork.Roles.FirstOrDefaultAsync(u=>u.Id ==Id);
                var roleDtos = _mapper.Map<RoleResponseDto>(roles);

                return ApiResponse<RoleResponseDto>.SuccessResponse(roleDtos, "Success");

            }
            catch (Exception ex)
            {
                return ApiResponse<RoleResponseDto>.ErrorResponse(
                    "An error occurred while retrieving users", 500);
            }
        }
        public async Task<ApiResponse<bool>> DeleteRole (int  id)
        {

            try
            {
                if (id <= 0)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        "Invalid role ID", 400);
                }

                var role = await _unitOfWork.Roles.GetByIdAsync(id);

                if (role == null)
                {
                    return ApiResponse<bool>.NotFoundResponse(
                        $"User with ID {id} not found");
                }
                else
                {
                    _unitOfWork.Roles.Remove(role); 
                    
                }

            await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "User deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "An error occurred while deleting the user", 500);
            }

        }
      

    }
    
    }
