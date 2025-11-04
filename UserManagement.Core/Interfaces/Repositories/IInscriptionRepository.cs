using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Repositories
{
    public  interface IInscriptionRepository : IGenericRepository<Inscription>
    {
        Task<Inscription?> GetByDateInscriptionAsync(DateTime Date);

    }
}
