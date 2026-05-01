using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class ApplicationUserRoleRepository : IApplicationUserRoleRepository
{
    private readonly EInvoiceDbContext _context;

    public ApplicationUserRoleRepository(EInvoiceDbContext context)
    {
        _context = context;
    }
    // 🔹 Get the First Role Assigned to a User
    public async Task<IdentityUserRole<Guid>?> FirstOrDefaultAsync(Guid userId)
    {
        return await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .FirstOrDefaultAsync();
    }
    //public async Task AssignRoleAsync(Guid userId, Guid roleId)
    //{
    //    var userRole = new ApplicationUserRole(userId, roleId);
    //    await _context.UserRoles.AddAsync(userRole);
    //}
    // Updated AssignRoleAsync to accept IdentityUserRole<Guid>
    public async Task AssignRoleAsync(IdentityUserRole<Guid> userRole)
    {
        await _context.UserRoles.AddAsync(userRole);
    }
    // 🔹 Remove All Roles for a User
    public async Task RemoveRoleAsync(Guid userId)
    {
        var userRoles = await _context.UserRoles
            .Where(ur => ur.UserId == userId)
            .ToListAsync();

        if (userRoles.Any())
        {
            _context.UserRoles.RemoveRange(userRoles);
            await _context.SaveChangesAsync(); // Ensure changes are committed
        }
    }

    public async Task<List<ApplicationRole>> GetRolesByUserIdAsync(Guid userId)
    {
        return await _context.Roles
            .Where(role => _context.UserRoles.Any(ur => ur.UserId == userId && ur.RoleId == role.Id))
            .ToListAsync();
    }

    public async Task<List<ApplicationUser>> GetUsersByRoleIdAsync(Guid roleId)
    {
        return await _context.Users
            .Where(user => _context.UserRoles.Any(ur => ur.RoleId == roleId && ur.UserId == user.Id))
            .ToListAsync();
    }
}