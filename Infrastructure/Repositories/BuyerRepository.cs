using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;
public class BuyerRepository : IBuyerRepository
{
    private readonly EInvoiceDbContext _context;

    public BuyerRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Buyer?> GetByIdAsync(int id)
    {
        return await _context.Buyers.FindAsync(id);
    }

    public IQueryable<Buyer> Query()
    {
        return _context.Buyers.AsQueryable();
    }

    public async Task<List<Buyer>> GetAllAsync()
    {
        return await _context.Buyers.Where(x => x.IsDeleted == false && x.IsActive == true).ToListAsync();
    }

    public async Task AddAsync(Buyer buyer)
    {
        await _context.Buyers.AddAsync(buyer);
    }

    public void Update(Buyer buyer)
    {
        _context.Buyers.Update(buyer);
    }

    public async Task DeleteAsync(int id)
    {
        var buyer = await _context.Buyers.FindAsync(id);
        if (buyer != null)
        {
            _context.Buyers.Remove(buyer);
        }
    }
    public async Task<Buyer?> GetByTinAsync(string tin)
    {
        return await _context.Buyers.Include(b => b.Address)
            .ThenInclude(a => a.State)
            .Include(b => b.Address)
            .ThenInclude(a => a.Country).FirstOrDefaultAsync(b => b.TIN == tin);
        //return await _context.Buyers
        //    .Include(b => b.Address.State)
        //    .Include(b => b.Address.Country)
        //    .FirstOrDefaultAsync(b => b.TIN == tin);
    }

    public async Task<Buyer> GetByTaxAndRegNumber(string tax, string regNumber)
    {
           var Buyer = await _context.Buyers.Where(x => x.TIN == tax && x.SSTRegistrationNumber == regNumber && x.IsDeleted == false && x.IsActive == true ).FirstOrDefaultAsync();    
            return Buyer;
    }

    public async Task DeleteByTaxAndRegNumber(string taxNumber, string regNumber)
    {
        var Buyer = await _context.Buyers.Where(x => x.TIN == taxNumber && x.SSTRegistrationNumber == regNumber && x.IsDeleted == false && x.IsActive == true).FirstOrDefaultAsync();
        
        if (Buyer != null)
        {
            Buyer.IsDeleted = true;
            _context.Buyers.Update(Buyer);
        }
    }
}
