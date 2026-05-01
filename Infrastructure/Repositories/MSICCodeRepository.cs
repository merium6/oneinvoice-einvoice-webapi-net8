using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class MSICCodeRepository : IMSICCodeRepository
{
    private readonly EInvoiceDbContext _context;

    public MSICCodeRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<MSICCode?> GetByIdAsync(int id)
    {
        return await _context.MSICCodes
            .Include(mc => mc.Category) // Include related Category
            .Include(mc => mc.Companies) // Include related Companies
            .FirstOrDefaultAsync(mc => mc.Id == id);
    }

    public async Task<List<MSICCode>> GetAllAsync()
    {
        return await _context.MSICCodes
            .Include(mc => mc.Category) // Include related Category
            .Include(mc => mc.Companies) // Include related Companies
            .ToListAsync();
    }

    public async Task<List<MSICCode>> GetByCategoryIdAsync(int categoryId)
    {
        return await _context.MSICCodes
            .Where(mc => mc.CategoryId == categoryId)
            .Include(mc => mc.Companies) // Include related Companies
            .ToListAsync();
    }

    public async Task AddAsync(MSICCode msicCode)
    {
        await _context.MSICCodes.AddAsync(msicCode);
    }

    public void Update(MSICCode msicCode)
    {
        _context.MSICCodes.Update(msicCode);
    }

    public async Task DeleteAsync(int id)
    {
        var msicCode = await _context.MSICCodes.FindAsync(id);
        if (msicCode != null)
        {
            _context.MSICCodes.Remove(msicCode);
        }
    }
    public async Task<MSICCode?> FirstOrDefaultAsync(Expression<Func<MSICCode, bool>> predicate)
    {
        return await _context.MSICCodes.FirstOrDefaultAsync(predicate);
    }

    public IQueryable<MSICCode> Query()
    {
        return _context.MSICCodes
            .Include(mc => mc.Category) // Include related Category
            .Include(mc => mc.Companies) // Include related Companies
            .AsQueryable();
    }
}