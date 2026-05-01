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
public class InvoiceLineItemRepository : IInvoiceLineItemRepository
{
    private readonly EInvoiceDbContext _context;

    public InvoiceLineItemRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<InvoiceLineItem?> GetByIdAsync(int id)
    {
        return await _context.InvoiceLineItems.FindAsync(id);
    }

    public IQueryable<InvoiceLineItem> Query()
    {
        return _context.InvoiceLineItems.AsQueryable();
    }

    public async Task<List<InvoiceLineItem>> GetAllAsync()
    {
        return await _context.InvoiceLineItems.ToListAsync();
    }

    public async Task AddAsync(InvoiceLineItem lineItem)
    {
        await _context.InvoiceLineItems.AddAsync(lineItem);
    }

    public void Update(InvoiceLineItem lineItem)
    {
        _context.InvoiceLineItems.Update(lineItem);
    }

    public async Task DeleteAsync(int id)
    {
        var lineItem = await _context.InvoiceLineItems.FindAsync(id);
        if (lineItem != null)
        {
            _context.InvoiceLineItems.Remove(lineItem);
        }
    }

    public async Task<InvoiceLineItem?> GetByInvoiceIdAsync(int id)
    {
        return await _context.InvoiceLineItems.Where(x => x.InvoiceId == id).FirstOrDefaultAsync();
    }
}