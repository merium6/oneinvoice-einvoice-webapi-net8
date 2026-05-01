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
    public class TaxTypeRepository : ITaxTypeRepository
    {
        private readonly EInvoiceDbContext _context;
        public TaxTypeRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<TaxType?> GetByIdAsync(int id)
        {
            return await _context.TaxTypes
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<TaxType> Query()
        {
            return _context.TaxTypes.AsQueryable();
        }
        public async Task<List<TaxType>> GetAllAsync()
        {
            return await _context.TaxTypes
                .ToListAsync();
        }
        public async Task AddAsync(TaxType taxType)
        {
            await _context.TaxTypes.AddAsync(taxType);
        }
        public void Update(TaxType taxType)
        {
            _context.TaxTypes.Update(taxType);
        }
        public async Task DeleteAsync(int id)
        {
            var taxType = await _context.TaxTypes.FindAsync(id);
            if (taxType != null)
            {
                _context.TaxTypes.Remove(taxType);
            }
        }
    }
}
