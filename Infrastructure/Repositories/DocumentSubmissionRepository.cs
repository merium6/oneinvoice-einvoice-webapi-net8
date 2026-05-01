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

public class DocumentSubmissionRepository : IDocumentSubmissionRepository
{
    private readonly EInvoiceDbContext _context;

    public DocumentSubmissionRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<DocumentSubmission?> GetByIdAsync(int id)
    {
        return await _context.DocumentSubmissions.FirstOrDefaultAsync(i => i.Id == id);
    }

    public IQueryable<DocumentSubmission> Query()
    {
        return _context.DocumentSubmissions.AsQueryable();
    }

    public async Task<List<DocumentSubmission>> GetAllAsync()
    {
        return await _context.DocumentSubmissions.ToListAsync();
    }

    public async Task AddAsync(DocumentSubmission invoice)
    {
        await _context.DocumentSubmissions.AddAsync(invoice);
    }

    public void Update(DocumentSubmission invoice)
    {
        _context.DocumentSubmissions.Update(invoice);
    }

    public async Task DeleteAsync(int id)
    {
        var documentSubmission = await _context.DocumentSubmissions.FindAsync(id);
        if (documentSubmission != null)
        {
            _context.DocumentSubmissions.Remove(documentSubmission);
        }
    }
}
