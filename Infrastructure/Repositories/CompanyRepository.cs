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

public class CompanyRepository : ICompanyRepository
{
    private readonly EInvoiceDbContext _context;

    public CompanyRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Company?> GetByIdAsync(int id)
    {
        return await _context.Companies
            .Include(c => c.Organization)
            .Include(c => c.SupplierAddress)
                .ThenInclude(x => x.Country)
            .Include(c => c.SupplierAddress)
                .ThenInclude(x => x.State)
            .Include(c => c.MSICCode)
            .Include(c => c.UserCompanies)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Company>> GetAllAsync()
    {
        return await _context.Companies
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Include(c => c.Organization)
            .Include(c => c.SupplierAddress)
            .Include(c => c.MSICCode)
            .Include(c => c.UserCompanies)
            .ToListAsync();
    }

    public async Task AddAsync(Company company)
    {
        await _context.Companies.AddAsync(company);
    }

    public void UpdateAsync(Company company)
    {
        _context.Companies.Update(company);
    }

    public async Task DeleteAsync(int id)
    {
        var company = await _context.Companies.FindAsync(id);
        if (company != null)
        {
            _context.Companies.Remove(company);
        }
    }
    public async Task<List<Company>> GetByIdsAsync(List<int> companyIds)
    {
        return await _context.Set<Company>().Where(c => companyIds.Contains(c.Id)).ToListAsync();
    }

    public IQueryable<Company> Query()
    {
        return _context.Companies
           //.Include(c => c.Organization)
           //.Include(c => c.MSICCode)
           //.Include(c => c.UserCompanies)
           .AsQueryable();
    }
    public async Task<List<Company>> GetByOrganizationIdAsync(int organizationId)
    {
        return await _context.Companies
            .Where(c => c.OrganizationId == organizationId)
            .ToListAsync();
    }
}