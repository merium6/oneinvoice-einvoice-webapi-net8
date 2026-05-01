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

public class ApplicationUserRepository : IApplicationUserRepository
{
    private readonly EInvoiceDbContext _context;

    public ApplicationUserRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<ApplicationUser?> GetByIdAsync(Guid id)
    {
        //return await _context.Users
        //    .Include(u => u.UserCompanies)
        //    .Include(u => u.UserRoles) // 🔹 Include UserRoles
        //            .ThenInclude(ur => ((ApplicationUserRole)ur).Role)// 🔹 Include Roles via UserRoles
        //    .FirstOrDefaultAsync(u => u.Id == id);
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);

        if (user != null)
        {
            var roles = await _context.Roles
                .FromSqlRaw(@"
                SELECT r.* FROM AspNetRoles r
                JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
                WHERE ur.UserId = {0}", user.Id)
                .ToListAsync();

            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .ToListAsync();

            user.UserRoles = userRoles.Select(ur => new ApplicationUserRole(
                ur.UserId,
                ur.RoleId,
                "System" // You can change this to the actual assigned user
            )
            {
                Role = roles.FirstOrDefault(r => r.Id == ur.RoleId)!
            }).ToList();
        }

        return user;
    }

    public async Task<List<ApplicationUser>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.UserCompanies)
            .ToListAsync();
    }

    public async Task AddAsync(ApplicationUser user)
    {
        await _context.Users.AddAsync(user);
    }

    public void UpdateAsync(ApplicationUser user)
    {
        _context.Users.Update(user);
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user != null)
        {
            _context.Users.Remove(user);
        }
    }
    //public async Task<ApplicationUser?> FirstOrDefaultAsync(Func<ApplicationUser, bool> predicate)
    //{
    //    //return await Task.FromResult(_context.Set<ApplicationUser>().FirstOrDefault(predicate));
    //    return await Task.FromResult(
    //    _context.Users
    //        .Include(u => u.UserRoles) // Ensure roles are loaded
    //            .ThenInclude(ur => ur.Role)
    //        .FirstOrDefault(predicate));


    //}
    public async Task<ApplicationUser?> FirstOrDefaultAsync(Expression<Func<ApplicationUser, bool>> predicate)
    {
        var user = await _context.Users.FirstOrDefaultAsync(predicate);

        if (user != null)
        {
            var roles = await _context.Roles
                .FromSqlRaw(@"
                SELECT r.* FROM AspNetRoles r
                JOIN AspNetUserRoles ur ON r.Id = ur.RoleId
                WHERE ur.UserId = {0}", user.Id)
                .ToListAsync();

            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .ToListAsync();

            user.UserRoles = userRoles.Select(ur => new ApplicationUserRole(
                ur.UserId,
                ur.RoleId,
                "System" // You can change this to the actual assigned user
            )
            {
                Role = roles.FirstOrDefault(r => r.Id == ur.RoleId)!
            }).ToList();
        }

        return user;
    }


    public IQueryable<ApplicationUser> Query()
    {
        return _context.Users
            .Include(u => u.UserCompanies)
            .AsQueryable();
    }

    public Task<ApplicationUser?> GetByEmailAsynce(string Email)
    {
        return _context.Users.FirstOrDefaultAsync(x => x.Email ==  Email && x.IsDeleted == false && x.IsActive==true);  
    }

    public Task<ApplicationUser?> GetByOTPCodeAsynce(string OTPCode)
    {
        return _context.Users.FirstOrDefaultAsync(x => x.OtpCode == OTPCode && x.IsDeleted == false && x.IsActive == true);
    }
}