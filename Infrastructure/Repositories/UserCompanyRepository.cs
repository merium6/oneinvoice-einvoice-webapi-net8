using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class UserCompanyRepository : IUserCompanyRepository
{
    private readonly EInvoiceDbContext _context;

    public UserCompanyRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<UserCompany?> GetByIdAsync(int id)
    {
        return await _context.UserCompanies
            .Include(uc => uc.User) // Include related User
            .Include(uc => uc.Company) // Include related Company
            .Include(uc => uc.Organization) // Include related Organization
            .FirstOrDefaultAsync(uc => uc.Id == id);
    }

    public async Task<List<UserCompany>> GetAllAsync()
    {
        return await _context.UserCompanies
            .Include(uc => uc.User)
            .Include(uc => uc.Company)
            .Include(uc => uc.Organization)
            .ToListAsync();
    }

    public async Task<List<UserCompany>> GetByUserIdAsync(Guid userId)
    {
        return await _context.UserCompanies
            .Where(uc => uc.UserId == userId)
            .Include(uc => uc.Company)
            .Include(uc => uc.Organization)
            .ToListAsync();
    }

    public async Task<List<UserCompany>> GetByCompanyIdAsync(int companyId)
    {
        return await _context.UserCompanies
            .Where(uc => uc.CompanyId == companyId)
            .Include(uc => uc.User)
            .Include(uc => uc.Organization)
            .ToListAsync();
    }

    public async Task<List<UserCompany>> GetByOrganizationIdAsync(int organizationId)
    {
        return await _context.UserCompanies
            .Where(uc => uc.OrganizationId == organizationId)
            .Include(uc => uc.User)
            .Include(uc => uc.Company)
            .ToListAsync();
    }

    public async Task AddAsync(UserCompany userCompany)
    {
        await _context.UserCompanies.AddAsync(userCompany);
    }

    public async Task AddRangeAsync(IEnumerable<UserCompany> userCompanies)
    {
        await _context.UserCompanies.AddRangeAsync(userCompanies);
    }
    public void Update(UserCompany userCompany)
    {
        _context.UserCompanies.Update(userCompany);
    }

    public async Task DeleteAsync(int id)
    {
        var userCompany = await _context.UserCompanies.FindAsync(id);
        if (userCompany != null)
        {
            _context.UserCompanies.Remove(userCompany);
        }
    }
    // 🔹 Remove Multiple UserCompanies
    public async Task RemoveRangeAsync(IEnumerable<UserCompany> userCompanies)
    {
        _context.UserCompanies.RemoveRange(userCompanies);
        await _context.SaveChangesAsync();
    }
}