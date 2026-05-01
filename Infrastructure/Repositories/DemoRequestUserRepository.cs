using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class DemoRequestUserRepository : IDemoRequestUserRepository
    {
        private readonly EInvoiceDbContext _context;
        public DemoRequestUserRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(DemoRequestUser User)
        {
           await _context.DemoRequestUsers.AddAsync(User);
        }
    }
}
