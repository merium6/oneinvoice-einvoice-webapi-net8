using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class EInvoiceTypeRepository : IEInvoiceTypeRepository
    {
        private readonly EInvoiceDbContext _context;
        public EInvoiceTypeRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<EInvoiceType?> GetByIdAsync(int id)
        {
            return await _context.EInvoiceTypes
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<EInvoiceType> Query()
        {
            return _context.EInvoiceTypes.AsQueryable();
        }
        public async Task<List<EInvoiceType>> GetAllAsync()
        {
            return await _context.EInvoiceTypes
                .ToListAsync();
        }
        public async Task AddAsync(EInvoiceType classificationCode)
        {
            await _context.EInvoiceTypes.AddAsync(classificationCode);
        }
        public void Update(EInvoiceType classificationCode)
        {
            _context.EInvoiceTypes.Update(classificationCode);
        }
        public async Task DeleteAsync(int id)
        {
            var eInvoiveType = await _context.EInvoiceTypes.FindAsync(id);
            if (eInvoiveType != null)
            {
                _context.EInvoiceTypes.Remove(eInvoiveType);
            }
        }
    }
}
