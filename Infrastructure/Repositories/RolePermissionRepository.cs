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

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly EInvoiceDbContext _context;

    public RolePermissionRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<RolePermission?> GetByIdAsync(int id)
    {
        return await _context.RolePermissions
            .Include(rp => rp.Role) // Include related Role
            .Include(rp => rp.Permission) // Include related Permission
            .FirstOrDefaultAsync(rp => rp.Id == id);
    }

    public async Task<List<RolePermission>> GetAllAsync()
    {
        return await _context.RolePermissions
            .Include(rp => rp.Role) // Include related Role
            .Include(rp => rp.Permission) // Include related Permission
            .ToListAsync();
    }
    public async Task<bool> UserHasPermission(string roleName, string apiEndpoint, List<string> permissionClaims)
    {
        return await _context.RolePermissions
            .Include(rp => rp.Permission)
            .Include(rp => rp.Role)
            .AnyAsync(rp =>
                rp.Role.Name == roleName &&
                rp.Permission.ApiEndpoint == apiEndpoint &&
                permissionClaims.Contains(rp.Permission.Name) // ✅ Check if any permission matches
            );
    }


    public async Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId)
    {
        return await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Include(rp => rp.Permission) // Include related Permission
            .ToListAsync();
    }

    public async Task<List<RolePermission>> GetByPermissionIdAsync(Guid permissionId)
    {
        return await _context.RolePermissions
            .Where(rp => rp.PermissionId == permissionId)
            .Include(rp => rp.Role) // Include related Role
            .ToListAsync();
    }

    public async Task AddAsync(RolePermission rolePermission)
    {
        await _context.RolePermissions.AddAsync(rolePermission);
    }

    public void Update(RolePermission rolePermission)
    {
        _context.RolePermissions.Update(rolePermission);
    }

    public async Task DeleteAsync(int id)
    {
        var rolePermission = await _context.RolePermissions.FindAsync(id);
        if (rolePermission != null)
        {
            _context.RolePermissions.Remove(rolePermission);
        }
    }
    public async Task<RolePermission?> FirstOrDefaultAsync(Expression<Func<RolePermission, bool>> predicate)
    {
        return await _context.RolePermissions.FirstOrDefaultAsync(predicate);
    }

    public IQueryable<RolePermission> Query()
    {
        return _context.RolePermissions
           .Include(rp => rp.Role) // Include related Role
           .Include(rp => rp.Permission) // Include related Permission
           .AsQueryable();
    }
}