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
public class ApplicationRoleRepository : IApplicationRoleRepository
{
    private readonly EInvoiceDbContext _context;

    public ApplicationRoleRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationRole?> GetByIdAsync(Guid id)
    {
        return await _context.Roles.FindAsync(id);
    }

    public async Task<List<ApplicationRole>> GetAllAsync()
    {
        return await _context.Roles.ToListAsync();
    }

    public async Task AddAsync(ApplicationRole role)
    {
        await _context.Roles.AddAsync(role);
    }

    public void UpdateAsync(ApplicationRole role)
    {
        _context.Roles.Update(role);
    }

    public async Task DeleteAsync(Guid id)
    {
        var role = await _context.Roles.FindAsync(id);
        if (role != null)
        {
            _context.Roles.Remove(role);
        }
    }
    public async Task<ApplicationRole?> FirstOrDefaultAsync(Expression<Func<ApplicationRole, bool>> predicate)
    {
        return await _context.Roles.FirstOrDefaultAsync(predicate);
    }

    public IQueryable<ApplicationRole> Query()
    {
        return _context.Roles.AsQueryable();
    }
}