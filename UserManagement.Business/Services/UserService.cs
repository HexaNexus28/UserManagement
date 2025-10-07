using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Business.Helpers;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;

namespace UserManagement.Business.Services
{
    /// <summary> 
    /// Service pour gérer les utilisateurs 
    /// Version simple pour comprendre le principe 
    /// </summary> 
   /* public class UserService  : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary> 
        /// Récupère un utilisateur par son ID 
        /// </summary> 
        public async Task<ApiResponse<UserResponseDto>>
GetUserByIdAsync(int id)
        {
            try
            {
                // 1. Demander au repository de chercher l'utilisateur 
                var user = await _unitOfWork.Users.GetByIdAsync(id);

                // 2. Vérifier si l'utilisateur existe 
                if (user == null)
                {
                    return
ApiResponse<UserResponseDto>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                // 3. Convertir l'entité User en UserResponseDto 
                var userDto = _mapper.Map<UserResponseDto>(user);

                // 4. Retourner la réponse avec succès 
                return ApiResponse<UserResponseDto>.SuccessResponse(
                    userDto,
                    "User retrieved successfully");
            }
            catch (Exception ex)
            {
                // En cas d'erreur, retourner une réponse d'erreur 
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    $"Error retrieving user: {ex.Message}",
                    500);
            }
        }

        /// <summary> 
        /// Crée un nouvel utilisateur 
        /// </summary> 
        public async Task<ApiResponse<UserResponseDto>>
CreateUserAsync(RegisterRequestDto dto)
        {
            try
            {
                // 1. Vérifier que le username est unique 
                var usernameExists = await
_unitOfWork.Users.ExistsAsync(
                    u => u.Username == dto.Username);

                if (usernameExists)
                {
                    return
ApiResponse<UserResponseDto>.ErrorResponse(
                        "Username already exists", 400);
                }

                // 2. Vérifier que l'email est unique 
                var emailExists = await
_unitOfWork.Users.ExistsAsync(
                    u => u.Email == dto.Email);

                if (emailExists)
                {
                    return
ApiResponse<UserResponseDto>.ErrorResponse(
                        "Email already exists", 400);
                }

                // 3. Convertir le DTO en entité User 
                var user = _mapper.Map<User>(dto);

                // 4. Hasher le mot de passe 
                user.PasswordHash =
PasswordHelper.HashPassword(dto.Password);

                // 5. Définir les valeurs par défaut 
                user.IsActive = true;
                user.RoleId = 3; // Role "User" par défaut 
                user.CreatedAt = DateTime.UtcNow;

                // 6. Ajouter l'utilisateur à la base de données 
                await _unitOfWork.Users.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();

                // 7. Recharger l'utilisateur avec son rôle 
                var createdUser = await
_unitOfWork.Users.GetUserWithRoleAsync(user.Id);

                // 8. Convertir en DTO et retourner 
                var userDto =
_mapper.Map<UserResponseDto>(createdUser);
                return ApiResponse<UserResponseDto>.CreatedResponse(
                    userDto,
                    "User created successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    $"Error creating user: {ex.Message}",
                    500);
            }
        }

        /// <summary> 
        /// Met à jour un utilisateur existant 
        /// </summary> 
        public async Task<ApiResponse<UserResponseDto>>
UpdateUserAsync(int id, UpdateUserDto dto)
        {
            try
            {
                // 1. Récupérer l'utilisateur existant 
                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                {
                    return
ApiResponse<UserResponseDto>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                // 2. Mettre à jour seulement les champs fournis 
                if (!string.IsNullOrEmpty(dto.Email))
                {
                    // Vérifier que le nouvel email est unique 
                    var emailExists = await
_unitOfWork.Users.ExistsAsync(
                        u => u.Email == dto.Email && u.Id != id);

                    if (emailExists)
                    {
                        return
ApiResponse<UserResponseDto>.ErrorResponse(
                            "Email already exists", 400);
                    }

                    user.Email = dto.Email;
                }

                if (!string.IsNullOrEmpty(dto.FirstName))
                    user.FirstName = dto.FirstName;

                if (!string.IsNullOrEmpty(dto.LastName))
                    user.LastName = dto.LastName;

                if (!string.IsNullOrEmpty(dto.PhoneNumber))
                    user.PhoneNumber = dto.PhoneNumber;

                // 3. Marquer la date de mise à jour 
                user.UpdatedAt = DateTime.UtcNow;

                // 4. Sauvegarder les modifications 
                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                // 5. Retourner l'utilisateur mis à jour 
                var userDto = _mapper.Map<UserResponseDto>(user);
                return ApiResponse<UserResponseDto>.SuccessResponse(
                    userDto,
                    "User updated successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<UserResponseDto>.ErrorResponse(
                    $"Error updating user: {ex.Message}",
                    500);
            }
        }

        /// <summary> 
        /// Supprime un utilisateur (soft delete) 
        /// </summary> 
        public async Task<ApiResponse<bool>> DeleteUserAsync(int id)
        {
            try
            {
                // 1. Récupérer l'utilisateur 
                var user = await _unitOfWork.Users.GetByIdAsync(id);

                if (user == null)
                {
                    return ApiResponse<bool>.NotFoundResponse(
                        $"User with ID {id} not found");
                }

                // 2. Faire un soft delete (désactiver au lieu de 
                //supprimer) 
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                // 3. Sauvegarder 
                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(
                    true,
                    "User deleted successfully");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    $"Error deleting user: {ex.Message}",
                    500);
            }
        }

        /// <summary> 
        /// Récupère tous les utilisateurs actifs 
        /// </summary> 
        public async Task<ApiResponse<IEnumerable<UserResponseDto>>>
GetAllUsersAsync()
        {
            try
            {
                var users = await
_unitOfWork.Users.GetActiveUsersAsync();
                var userDtos =
_mapper.Map<IEnumerable<UserResponseDto>>(users);

                return
ApiResponse<IEnumerable<UserResponseDto>>.SuccessResponse(
                    userDtos,
                    $"Retrieved {userDtos.Count()} users");
            }
            catch (Exception ex)
            {
                return
ApiResponse<IEnumerable<UserResponseDto>>.ErrorResponse(
                    $"Error retrieving users: {ex.Message}",
                    500);
            }
        }

        // Implémentation simplifiée des autres méthodes de 
        //l'interface 
        public Task<ApiResponse<PagedResponse<UserResponseDto>>>
GetUsersPagedAsync(
            int pageNumber, int pageSize, string? searchTerm, int?
roleId, bool? isActive)
        {
            throw new NotImplementedException("Pagination will be implemented later"); 
        }

        public Task<ApiResponse<bool>> ChangePasswordAsync(int
userId, ChangePasswordDto dto)
        {
            throw new NotImplementedException();
        }

        // ... autres méthodes non implémentées pour l'instant 
    }*/
}
