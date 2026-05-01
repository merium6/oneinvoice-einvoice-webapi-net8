using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IApplicationRoleRepository
{
    Task<ApplicationRole?> GetByIdAsync(Guid id);
    Task<List<ApplicationRole>> GetAllAsync();
    IQueryable<ApplicationRole> Query();
    Task AddAsync(ApplicationRole role);
    void UpdateAsync(ApplicationRole role);
    Task DeleteAsync(Guid id);
    Task<ApplicationRole?> FirstOrDefaultAsync(Expression<Func<ApplicationRole, bool>> predicate);
}