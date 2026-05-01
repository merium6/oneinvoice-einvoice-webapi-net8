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

public class MenuRepository : IMenuRepository
{
    private readonly EInvoiceDbContext _context;

    public MenuRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Menu?> GetByIdAsync(int id)
    {
        return await _context.Menus.Include(m => m.SubMenus)
                                   .Include(m => m.Permissions)
                                   .Include(m => m.MenuRoles)
                                   .FirstOrDefaultAsync(m => m.Id == id);
    }

    public IQueryable<Menu> Query()
    {
        return _context.Menus
            .Include(m => m.SubMenus)
            .Include(m => m.Permissions)
            .Include(m => m.MenuRoles)
            .AsQueryable();
    }

    public async Task<List<Menu>> GetAllAsync()
    {
        return await _context.Menus.Include(m => m.SubMenus)
                                   .Include(m => m.Permissions)
                                   .Include(m => m.MenuRoles)
                                   .ToListAsync();
    }

    public async Task AddAsync(Menu menu)
    {
        await _context.Menus.AddAsync(menu);
    }

    public void UpdateAsync(Menu menu)
    {
        _context.Menus.Update(menu);
    }

    public async Task DeleteAsync(int id)
    {
        var menu = await _context.Menus.FindAsync(id);
        if (menu != null)
        {
            _context.Menus.Remove(menu);
        }
    }
}
