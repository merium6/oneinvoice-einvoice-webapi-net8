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

public class SubMenuRepository : ISubMenuRepository
{
    private readonly EInvoiceDbContext _context;

    public SubMenuRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<SubMenu?> GetByIdAsync(int id)
    {
        return await _context.SubMenus
            .Include(s => s.Menu)
            .Include(s => s.Permissions)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public IQueryable<SubMenu> Query()
    {
        return _context.SubMenus
            .Include(s => s.Menu)
            .Include(s => s.Permissions)
            .AsQueryable();
    }

    public async Task<List<SubMenu>> GetAllAsync()
    {
        return await _context.SubMenus
            .Include(s => s.Menu)
            .Include(s => s.Permissions)
            .ToListAsync();
    }

    public async Task AddAsync(SubMenu subMenu)
    {
        await _context.SubMenus.AddAsync(subMenu);
    }

    public void UpdateAsync(SubMenu subMenu)
    {
        _context.SubMenus.Update(subMenu);
    }

    public async Task DeleteAsync(int id)
    {
        var subMenu = await _context.SubMenus.FindAsync(id);
        if (subMenu != null)
        {
            _context.SubMenus.Remove(subMenu);
        }
    }
}