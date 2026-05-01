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
    public class CurrencyRepository : ICurrencyRepository
    {
        private readonly EInvoiceDbContext _context;
        public CurrencyRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<CurrencyCode?> GetByIdAsync(int id)
        {
            return await _context.CurrencyCodes
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<CurrencyCode> Query()
        {
            return _context.CurrencyCodes.AsQueryable();
        }
        public async Task<List<CurrencyCode>> GetAllAsync()
        {
            return await _context.CurrencyCodes
                .ToListAsync();
        }
        public async Task AddAsync(CurrencyCode currencyCode)
        {
            await _context.CurrencyCodes.AddAsync(currencyCode);
        }
        public void Update(CurrencyCode currencyCode)
        {
            _context.CurrencyCodes.Update(currencyCode);
        }
        public async Task DeleteAsync(int id)
        {
            var currencyCode = await _context.CurrencyCodes.FindAsync(id);
            if (currencyCode != null)
            {
                _context.CurrencyCodes.Remove(currencyCode);
            }
        }
    }
}
