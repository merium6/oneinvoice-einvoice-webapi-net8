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

public class MSICCategoryRepository : IMSICCategoryRepository
{
    private readonly EInvoiceDbContext _context;

    public MSICCategoryRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<MSICCategory?> GetByIdAsync(int id)
    {
        return await _context.MSICCategories
            .Include(mc => mc.MSICCodes) // Include related MSICCodes
            .FirstOrDefaultAsync(mc => mc.Id == id);
    }

    public async Task<List<MSICCategory>> GetAllAsync()
    {
        return await _context.MSICCategories
            .Include(mc => mc.MSICCodes) // Include related MSICCodes
            .ToListAsync();
    }

    public async Task AddAsync(MSICCategory msicCategory)
    {
        await _context.MSICCategories.AddAsync(msicCategory);
    }

    public void Update(MSICCategory msicCategory)
    {
        _context.MSICCategories.Update(msicCategory);
    }

    public async Task DeleteAsync(int id)
    {
        var msicCategory = await _context.MSICCategories.FindAsync(id);
        if (msicCategory != null)
        {
            _context.MSICCategories.Remove(msicCategory);
        }
    }
    public async Task<bool> AnyAsync(Expression<Func<MSICCode, bool>> predicate)
    {
        return await _context.MSICCodes.AnyAsync(predicate);
    }

    public IQueryable<MSICCategory> Query()
    {
        return _context.MSICCategories
           .Include(mc => mc.MSICCodes) // Include related MSICCodes
           .AsQueryable();
    }
}