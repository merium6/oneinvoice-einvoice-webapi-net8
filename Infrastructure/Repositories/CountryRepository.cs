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
    public class CountryRepository : ICountryRepository
    {
        private readonly EInvoiceDbContext _context;
        public CountryRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<Country?> GetByIdAsync(int id)
        {
            return await _context.Countries
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<Country> Query()
        {
            return _context.Countries.AsQueryable();
        }
        public async Task<List<Country>> GetAllAsync()
        {
            return await _context.Countries
                .ToListAsync();
        }
        public async Task AddAsync(Country country)
        {
            await _context.Countries.AddAsync(country);
        }
        public void Update(Country country)
        {
            _context.Countries.Update(country);
        }
        public async Task DeleteAsync(int id)
        {
            var countries = await _context.Countries.FindAsync(id);
            if (countries != null)
            {
                _context.Countries.Remove(countries);
            }
        }
    }
}
