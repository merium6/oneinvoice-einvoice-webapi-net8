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

class OrganizationRepository : IOrganizationRepository
{
    private readonly EInvoiceDbContext _context;

    public OrganizationRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Organization?> GetByIdAsync(int id)
    {
        return await _context.Organizations
                             .Include(o => o.Companies)
                             .Include(o => o.UserCompanies)
                             .FirstOrDefaultAsync(o => o.Id == id);
    }

    public IQueryable<Organization> Query()
    {
        return _context.Organizations
            .Include(o => o.Companies)
            .Include(o => o.UserCompanies)
            .AsQueryable();
    }

    public async Task<List<Organization>> GetAllAsync()
    {
        return await _context.Organizations
                             .Include(o => o.Companies)
                             .Include(o => o.UserCompanies)
                             .ToListAsync();
    }

    public async Task AddAsync(Organization organization)
    {
        await _context.Organizations.AddAsync(organization);
    }

    public void Update(Organization organization)
    {
        _context.Organizations.Update(organization);
    }

    public async Task DeleteAsync(int id)
    {
        var organization = await _context.Organizations.FindAsync(id);
        if (organization != null)
        {
            _context.Organizations.Remove(organization);
        }
    }
    public async Task<List<Organization>> GetByIdsAsync(List<int> organizationIds)
    {
        return await _context.Set<Organization>().Where(o => organizationIds.Contains(o.Id)).ToListAsync();
    }
}
