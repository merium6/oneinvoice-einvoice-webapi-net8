using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id);
    Task<List<Company>> GetAllAsync();
    IQueryable<Company> Query();
    Task AddAsync(Company company);
    void UpdateAsync(Company company);
    Task DeleteAsync(int id);
    Task<List<Company>> GetByIdsAsync(List<int> companyIds);
    Task<List<Company>> GetByOrganizationIdAsync(int organizationId);
}