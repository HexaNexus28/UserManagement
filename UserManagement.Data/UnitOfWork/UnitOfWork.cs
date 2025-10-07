using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Data.Context;
using UserManagement.Data.Repositories;

namespace UserManagement.Data.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;

        // Repositories lazy loading 
        private IUserRepository? _userRepository;
        private IRoleRepository? _roleRepository;
        private IAuditLogRepository? _auditLogRepository;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        /// <summary> 
        /// Accès au repository Users (création lazy) 
        /// </summary> 
        public IUserRepository Users
        {
            get
            {
                _userRepository ??= new UserRepository(_context);
                return _userRepository;
            }
        }

        /// <summary> 
        /// Accès au repository Roles (création lazy) 
        /// </summary> 
      /*  public IRoleRepository Roles
        {
            get
            {
                _roleRepository ??= new RoleRepository(_context);
                return _roleRepository;
            }
        }

        /// <summary> 
        /// Accès au repository AuditLogs (création lazy) 
        /// </summary> 
        public IAuditLogRepository AuditLogs
        {
            get
            {
                _auditLogRepository ??= new AuditLogRepository(_context);
                return _auditLogRepository;
            }
        }
      */
        /// <summary> 
        /// Sauvegarde tous les changements en attente 
        /// </summary> 
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary> 
        /// Démarre une transaction 
        /// </summary> 
        public async Task BeginTransactionAsync()
        {
            _transaction = await
_context.Database.BeginTransactionAsync();
        }

        /// <summary> 
        /// Valide la transaction 
        /// </summary> 
        public async Task CommitTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary> 
        /// Annule la transaction 
        /// </summary> 
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary> 
        /// Libère les ressources 
        /// </summary> 
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }
        }
    }
}
