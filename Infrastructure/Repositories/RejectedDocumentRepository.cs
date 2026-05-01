using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class RejectedDocumentRepository : IRejectedDocumentRepository
{
    private readonly EInvoiceDbContext _context;

    public RejectedDocumentRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<RejectedDocument?> GetByIdAsync(int id)
    {
        return await _context.RejectedDocuments.FirstOrDefaultAsync(i => i.Id == id);
    }

    public IQueryable<RejectedDocument> Query()
    {
        return _context.RejectedDocuments.AsQueryable();
    }

    public async Task<List<RejectedDocument>> GetAllAsync()
    {
        return await _context.RejectedDocuments.ToListAsync();
    }

    public async Task AddAsync(RejectedDocument invoice)
    {
        await _context.RejectedDocuments.AddAsync(invoice);
    }

    public void Update(RejectedDocument invoice)
    {
        _context.RejectedDocuments.Update(invoice);
    }

    public async Task DeleteAsync(int id)
    {
        var rejectDocument = await _context.RejectedDocuments.FindAsync(id);
        if (rejectDocument != null)
        {
            _context.RejectedDocuments.Remove(rejectDocument);
        }
    }
}
