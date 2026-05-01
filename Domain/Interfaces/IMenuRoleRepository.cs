using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IMenuRoleRepository
{
    Task<MenuRole?> GetByIdAsync(int id);
    Task<List<MenuRole>> GetAllAsync();
    IQueryable<MenuRole> Query();
    Task<List<MenuRole>> GetByRoleIdAsync(Guid roleId);
    Task AddAsync(MenuRole menuRole);
    void Update(MenuRole menuRole);
    Task DeleteAsync(int id);
}