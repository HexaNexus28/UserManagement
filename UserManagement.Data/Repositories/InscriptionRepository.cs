using Microsoft.EntityFrameworkCore;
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
    public class InscriptionRepository : GenericRepository<Inscription>, IInscriptionRepository
    {
        public InscriptionRepository(ApplicationDbContext context)
            : base(context)
        {
        }
        public async Task<Inscription?> GetByDateInscriptionAsync(DateTime Date)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.DateInscription == Date);
        }


    }
}
