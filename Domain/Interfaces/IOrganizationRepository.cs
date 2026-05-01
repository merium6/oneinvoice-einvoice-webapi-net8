using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(int id);
    IQueryable<Organization> Query();
    Task<List<Organization>> GetAllAsync();
    Task AddAsync(Organization organization);
    void Update(Organization organization);
    Task DeleteAsync(int id);
    Task<List<Organization>> GetByIdsAsync(List<int> organizationIds);
}