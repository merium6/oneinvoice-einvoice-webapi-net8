using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IPermissionRepository
{
    Task<Permission?> GetByIdAsync(Guid id);
    IQueryable<Permission> Query();
    Task<List<Permission>> GetAllAsync();
    Task AddAsync(Permission permission);
    void UpdateAsync(Permission permission);
    Task DeleteAsync(Guid id);
}