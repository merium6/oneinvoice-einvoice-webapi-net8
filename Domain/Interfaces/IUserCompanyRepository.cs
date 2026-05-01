using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IUserCompanyRepository
{
    Task<UserCompany?> GetByIdAsync(int id);
    Task<List<UserCompany>> GetAllAsync();
    Task<List<UserCompany>> GetByUserIdAsync(Guid userId);
    Task<List<UserCompany>> GetByCompanyIdAsync(int companyId);
    Task<List<UserCompany>> GetByOrganizationIdAsync(int organizationId);
    Task AddAsync(UserCompany userCompany);
    void Update(UserCompany userCompany);
    Task DeleteAsync(int id);
    Task AddRangeAsync(IEnumerable<UserCompany> userCompanies);
    Task RemoveRangeAsync(IEnumerable<UserCompany> userCompanies);
}