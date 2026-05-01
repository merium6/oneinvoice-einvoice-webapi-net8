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
public class PermissionRepository : IPermissionRepository
{
    private readonly EInvoiceDbContext _context;

    public PermissionRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Permission?> GetByIdAsync(Guid id)
    {
        return await _context.Permissions
            .Include(p => p.Menu)
            .Include(p => p.SubMenu)
            .Include(p => p.RolePermissions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public IQueryable<Permission> Query()
    {
        return _context.Permissions
            .Include(p => p.Menu)
            .Include(p => p.SubMenu)
            .Include(p => p.RolePermissions)
            .AsQueryable();
    }

    public async Task<List<Permission>> GetAllAsync()
    {
        return await _context.Permissions
            .Include(p => p.Menu)
            .Include(p => p.SubMenu)
            .Include(p => p.RolePermissions)
            .ToListAsync();
    }

    public async Task AddAsync(Permission permission)
    {
        await _context.Permissions.AddAsync(permission);
    }

    public void UpdateAsync(Permission permission)
    {
        _context.Permissions.Update(permission);
    }

    public async Task DeleteAsync(Guid id)
    {
        var permission = await _context.Permissions.FindAsync(id);
        if (permission != null)
        {
            _context.Permissions.Remove(permission);
        }
    }
}