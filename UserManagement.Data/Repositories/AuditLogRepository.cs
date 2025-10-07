using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;

namespace UserManagement.Data.Repositories
{
  /*  public class AuditLogRepository : GenericRepository<AuditLog>,IAuditLogRepository
    {
        public AuditLogRepository(AppDbContext context) :
base(context)
        {
        }

        /// <summary> 
        /// Récupère les logs d'audit d'un utilisateur 
        /// </summary> 
        public async Task<IEnumerable<AuditLog>>
GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp).ToListAsync();
        }

        /// <summary> 
        /// Récupère les logs d'une entité spécifique 
        /// </summary> 
        public async Task<IEnumerable<AuditLog>>
GetByEntityAsync(string entityName, int entityId)
        {
            return await _dbSet
                .Where(a => a.EntityName == entityName && a.EntityId == entityId)
                .OrderByDescending(a => a.Timestamp).ToListAsync();
        }

        /// <summary> 
        /// Récupère les logs dans une plage de dates 
        /// </summary> 
        public async Task<IEnumerable<AuditLog>>
GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(a => a.Timestamp >= startDate && a.Timestamp
<= endDate)
                .OrderByDescending(a => a.Timestamp)
                .ToListAsync();
        }

        /// <summary> 
        /// Récupère les logs récents 
        /// </summary> 
        public async Task<IEnumerable<AuditLog>>
GetRecentLogsAsync(int count = 100)
        {
            return await _dbSet
                .OrderByDescending(a => a.Timestamp)
                .Take(count)
                .Include(a => a.User)
                .ToListAsync();
        

        /// <summary> 
        /// Enregistre une action dans les logs 
        /// </summary> 
        public async Task LogActionAsync(
            string action,
            string entityName,
            int entityId,
            int? userId,
            string? oldValues,
            string? newValues,
            string? ipAddress)
        {
            var auditLog = new AuditLog
            {
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                UserId = userId,
                OldValues = oldValues,
                NewValues = newValues,
                Timestamp = DateTime.UtcNow,
                IpAddress = ipAddress
            };

            await _dbSet.AddAsync(auditLog);
            await _context.SaveChangesAsync();
        }
    }*/
}
