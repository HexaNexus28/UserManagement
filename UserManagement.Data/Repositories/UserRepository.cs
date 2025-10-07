using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;

namespace UserManagement.Data.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) :
base(context)
        {
        }

        /// <summary> 
        /// Override pour inclure le rôle lors de la récupération  par ID
        /// </summary> 
        public override async Task<User?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        /// <summary> 
        /// Override pour inclure les rôles lors de la récupération   de tous les utilisateurs
        /// </summary> 
        public override async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _dbSet
                .Include(u => u.Role)
                .ToListAsync();
        }

        /// <summary> 
        /// Récupère un utilisateur par son username 
        /// </summary> 
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username.ToLower() ==
username.ToLower());
        }

        /// <summary> 
        /// Récupère un utilisateur par son email 
        /// </summary> 
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() ==
email.ToLower());
        }

        /// <summary> 
        /// Récupère un utilisateur par username ou email 
        /// Utile pour la connexion 
        /// </summary> 
        public async Task<User?> GetByUsernameOrEmailAsync(string
usernameOrEmail)
        {
            var loweredInput = usernameOrEmail.ToLower();
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u =>
                    u.Username.ToLower() == loweredInput ||
                    u.Email.ToLower() == loweredInput);
        }

        /// <summary> 
        /// Récupère un utilisateur avec son rôle 
        /// </summary> 
        public async Task<User?> GetUserWithRoleAsync(int userId)
        {
            return await _dbSet
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        /// <summary> 
        /// Récupère tous les utilisateurs d'un rôle spécifique 
        /// </summary> 
        public async Task<IEnumerable<User>> GetUsersByRoleAsync(int
roleId)
        {
            return await _dbSet
                .Include(u => u.Role)
                .Where(u => u.RoleId == roleId)
                .ToListAsync();
        }

        /// <summary> 
        /// Récupère tous les utilisateurs actifs 
        /// </summary> 
        public async Task<IEnumerable<User>> GetActiveUsersAsync()
        {
            return await _dbSet
                .Include(u => u.Role)
                .Where(u => u.IsActive)
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        /// <summary> 
        /// Récupère tous les utilisateurs inactifs 
        /// </summary> 
        public async Task<IEnumerable<User>> GetInactiveUsersAsync()
        {
            return await _dbSet
                .Include(u => u.Role)
                .Where(u => !u.IsActive)
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        /// <summary> 
        /// Vérifie si un username est unique 
        /// </summary> 
        public async Task<bool> IsUsernameUniqueAsync(string
username, int? excludeUserId = null)
        {
            var query = _dbSet.Where(u => u.Username.ToLower() ==
username.ToLower());

            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id !=
excludeUserId.Value);
            }

            return !await query.AnyAsync();
        }

        /// <summary> 
        /// Vérifie si un email est unique 
        /// </summary> 
        public async Task<bool> IsEmailUniqueAsync(string email,
int? excludeUserId = null)
        {
            var query = _dbSet.Where(u => u.Email.ToLower() ==
email.ToLower());

            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id !=
excludeUserId.Value);
            }

            return !await query.AnyAsync();
        }

        /// <summary> 
        /// Met à jour la date de dernière connexion 
        /// </summary> 
        public async Task UpdateLastLoginAsync(int userId)
        {
            var user = await _dbSet.FindAsync(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        /// <summary> 
        /// Recherche des utilisateurs par terme 
        /// Recherche dans : username, email, prénom, nom 
        /// </summary> 
        public async Task<IEnumerable<User>> SearchUsersAsync(string
searchTerm)
        {
            var loweredSearch = searchTerm.ToLower();

            return await _dbSet
                .Include(u => u.Role)
                .Where(u =>
u.Username.ToLower().Contains(loweredSearch) ||
                           u.Email.ToLower().Contains(loweredSearch)
||

u.FirstName.ToLower().Contains(loweredSearch) ||

u.LastName.ToLower().Contains(loweredSearch))
                .OrderBy(u => u.Username)
                .ToListAsync();
        }

        Task<User?> IUserRepository.GetByUsernameAsync(string username)
        {
            throw new NotImplementedException();
        }

        Task<User?> IUserRepository.GetByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }

        Task<User?> IUserRepository.GetByUsernameOrEmailAsync(string usernameOrEmail)
        {
            throw new NotImplementedException();
        }

        Task<User?> IUserRepository.GetUserWithRoleAsync(int userId)
        {
            throw new NotImplementedException();
        }

        Task<User?> IUserRepository.GetUserWithDetailsAsync(int userId)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<User>> IUserRepository.GetUsersByRoleAsync(int roleId)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<User>> IUserRepository.GetActiveUsersAsync()
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<User>> IUserRepository.GetInactiveUsersAsync()
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<User>> IUserRepository.GetUsersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        Task<bool> IUserRepository.IsUsernameUniqueAsync(string username, int? excludeUserId)
        {
            throw new NotImplementedException();
        }

        Task<bool> IUserRepository.IsEmailUniqueAsync(string email, int? excludeUserId)
        {
            throw new NotImplementedException();
        }

        Task IUserRepository.UpdateLastLoginAsync(int userId)
        {
            throw new NotImplementedException();
        }

        Task IUserRepository.UpdatePasswordAsync(int userId, string passwordHash)
        {
            throw new NotImplementedException();
        }

        Task IUserRepository.SetUserStatusAsync(int userId, bool isActive)
        {
            throw new NotImplementedException();
        }

        Task IUserRepository.UpdateRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<User>> IUserRepository.SearchUsersAsync(string searchTerm)
        {
            throw new NotImplementedException();
        }

        Task<PagedResponse<User>> IUserRepository.SearchUsersPagedAsync(string? searchTerm, int? roleId, bool? isActive, int pageNumber, int pageSize, string? sortBy, bool ascending)
        {
            throw new NotImplementedException();
        }

        Task<UserStatsDto> IUserRepository.GetUserStatisticsAsync(int userId)
        {
            throw new NotImplementedException();
        }

        Task<Dictionary<string, int>> IUserRepository.GetUserCountByRoleAsync()
        {
            throw new NotImplementedException();
        }
    }
}
