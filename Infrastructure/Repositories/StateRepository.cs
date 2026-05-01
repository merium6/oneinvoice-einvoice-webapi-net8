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
    public class StateRepository : IStateRepository
    {
        private readonly EInvoiceDbContext _context;
        public StateRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<State?> GetByIdAsync(int id)
        {
            return await _context.States
                        .Include(s =>s.Country)
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<State> Query()
        {
            return _context.States
                    .Include(s => s.Country)
                    .AsQueryable();
        }
        public async Task<List<State>> GetAllAsync()
        {
            return await _context.States
                .ToListAsync();
        }
        public async Task AddAsync(State state)
        {
            await _context.States.AddAsync(state);
        }
        public void Update(State state)
        {
            _context.States.Update(state);
        }
        public async Task DeleteAsync(int id)
        {
            var state = await _context.States.FindAsync(id);
            if (state != null)
            {
                _context.States.Remove(state);
            }
        }
        public async Task<List<State>> GetByCountryIdAsync(int countryId)
        {
            return await _context.States
                .Where(s => s.CountryId == countryId)
                .ToListAsync();
        }
    }
}
