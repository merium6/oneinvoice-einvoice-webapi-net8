using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IApplicationUserRepository
{
    Task<ApplicationUser?> GetByIdAsync(Guid id);

    Task<List<ApplicationUser>> GetAllAsync();
    IQueryable<ApplicationUser> Query();
    Task AddAsync(ApplicationUser user);
    void UpdateAsync(ApplicationUser user);
    Task DeleteAsync(Guid id);
    //Task<ApplicationUser?> FirstOrDefaultAsync(Func<ApplicationUser, bool> predicate);
    Task<ApplicationUser?> FirstOrDefaultAsync(Expression<Func<ApplicationUser, bool>> predicate);
    Task<ApplicationUser?> GetByEmailAsynce(string Email);
    Task<ApplicationUser?> GetByOTPCodeAsynce(string OTPCode);
}
