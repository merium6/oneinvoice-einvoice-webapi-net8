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

public class MenuRoleRepository : IMenuRoleRepository
{
    private readonly EInvoiceDbContext _context;

    public MenuRoleRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<MenuRole?> GetByIdAsync(int id)
    {
        return await _context.MenuRoles
            .Include(mr => mr.Role)
            .Include(mr => mr.Menu)
            .Include(mr => mr.SubMenu)
            .FirstOrDefaultAsync(mr => mr.Id == id);
    }

    public async Task<List<MenuRole>> GetAllAsync()
    {
        return await _context.MenuRoles
            .Include(mr => mr.Role)
            .Include(mr => mr.Menu)
            .Include(mr => mr.SubMenu)
            .ToListAsync();
    }

    public async Task<List<MenuRole>> GetByRoleIdAsync(Guid roleId)
    {
        return await _context.MenuRoles
            .Where(mr => mr.RoleId == roleId)
            .Include(mr => mr.Role)
            .Include(mr => mr.Menu)
            .Include(mr => mr.SubMenu)
            .ToListAsync();
    }

    public async Task AddAsync(MenuRole menuRole)
    {
        await _context.MenuRoles.AddAsync(menuRole);
    }

    public void Update(MenuRole menuRole)
    {
        _context.MenuRoles.Update(menuRole);
    }

    public async Task DeleteAsync(int id)
    {
        var menuRole = await _context.MenuRoles.FindAsync(id);
        if (menuRole != null)
        {
            _context.MenuRoles.Remove(menuRole);
        }
    }

    public IQueryable<MenuRole> Query()
    {
        return _context.MenuRoles
            .Include(mr => mr.Role)
            .Include(mr => mr.Menu)
            .Include(mr => mr.SubMenu)
            .AsQueryable();
    }
}