using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IRolePermissionRepository
{
    Task<RolePermission?> GetByIdAsync(int id);
    Task<List<RolePermission>> GetAllAsync();
    Task<bool> UserHasPermission(string roleName, string apiEndpoint, List<string> permissionClaims);
    IQueryable<RolePermission> Query();
    Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId);
    Task<List<RolePermission>> GetByPermissionIdAsync(Guid permissionId);
    Task AddAsync(RolePermission rolePermission);
    void Update(RolePermission rolePermission);
    Task DeleteAsync(int id);
    Task<RolePermission?> FirstOrDefaultAsync(Expression<Func<RolePermission, bool>> predicate);
}