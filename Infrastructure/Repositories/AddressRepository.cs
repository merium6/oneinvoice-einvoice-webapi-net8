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
    public class AddressRepository : IAddressRepository
    {
        private readonly EInvoiceDbContext _context;
        public AddressRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<Address?> GetByIdAsync(int id)
        {
            return await _context.Addresses
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<Address> Query()
        {
            return _context.Addresses.AsQueryable();
        }
        public async Task<List<Address>> GetAllAsync()
        {
            return await _context.Addresses
                .ToListAsync();
        }
        public async Task AddAsync(Address address)
        {
            await _context.Addresses.AddAsync(address);
        }
        public void Update(Address address)
        {
            _context.Addresses.Update(address);
        }
        public async Task DeleteAsync(int id)
        {
            var address = await _context.Addresses.FindAsync(id);
            if (address != null)
            {
                _context.Addresses.Remove(address);
            }
        }
    }
}
