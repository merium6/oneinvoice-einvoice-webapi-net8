using Domain.DTO.EmailDto;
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
public class InvoiceRepository : IInvoiceRepository
{
    private readonly EInvoiceDbContext _context;

    public InvoiceRepository(EInvoiceDbContext context)
    {
        _context = context;
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _context.Invoices.Include(i => i.Buyer).FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Invoice?> GetAllByIdAsync(int id)
    {
        return await _context.Invoices.Include(x => x.TaxDetails).Include(x => x.Supplier).
            ThenInclude(x => x.SupplierAddress).ThenInclude(x => x.Country).
            Include(x => x.Supplier).ThenInclude(x => x.MSICCode).Include(x => x.EInvoiceType).Include(i => i.Buyer).ThenInclude(x => x.Address).ThenInclude(x => x.Country ).FirstOrDefaultAsync(i => i.Id == id);
    }

    //return _context.Invoices.Include(i => i.Buyer).AsQueryable();
    //return _context.Invoices
    //    .Include(i => i.Buyer)
    //    .Include(i => i.Supplier)
    //    .Include(i => i.InvoiceLineItems)
    //    .Include(i => i.DocumentSubmissions)
    //    .AsQueryable();
    public IQueryable<Invoice> Query()
    {
        return _context.Invoices
            .Include(i => i.Buyer)
            .Include(i => i.Supplier)
            .Include(i => i.InvoiceLineItems)
            .Include(i => i.DocumentSubmissions)
                .ThenInclude(ds=>ds.DocumentDetails)
                    .ThenInclude(dd=>dd.ValidationStepResults)
                        .ThenInclude(vsr=>vsr.Error)
            .AsQueryable();
    }
    public async Task<Invoice?> GetByAnyAsync(int? invoiceId, string? invoiceNumber, string? uuid)
    {
        var query = _context.Invoices
            .Include(i => i.Buyer)
            .Include(i => i.Supplier)
            .Include(i => i.InvoiceLineItems)
            .Include(i => i.DocumentSubmissions)
                .ThenInclude(ds=>ds.DocumentDetails)
                    .ThenInclude(dd=>dd.ValidationStepResults)
                        .ThenInclude(vsr=>vsr.Error)
            .AsQueryable();

        if (invoiceId is not null)
            query = query.Where(i => i.Id == invoiceId);
        else if (!string.IsNullOrWhiteSpace(invoiceNumber))
            query = query.Where(i => i.InvoiceNumber == invoiceNumber);
        else if (!string.IsNullOrWhiteSpace(uuid))
            query = query.Where(i => i.Uuid == uuid);
        else
            return null;

        return await query.FirstOrDefaultAsync();
    }


    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _context.Invoices.Include(i => i.Buyer).ToListAsync();
    }

    public async Task AddAsync(Invoice invoice)
    {
        await _context.Invoices.AddAsync(invoice);
    }

    public void Update(Invoice invoice)
    {
        _context.Invoices.Update(invoice);
    }

    public async Task DeleteAsync(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice != null)
        {
            _context.Invoices.Remove(invoice);
        }
    }
    public async Task<Invoice> GetInvoicesByUserAsync(List<int> companyId)
    {
        var invoice = await _context.Invoices
            .Include(i => i.InvoiceLineItems)
            .Include(i => i.DocumentSubmissions)
            .Include(i => i.Supplier)
            .Where(i => companyId.Contains(i.SupplierId))
            .FirstOrDefaultAsync();
        return invoice;
    }
    public async Task<Invoice> GetInvoiceByInvoiceNumberAsync(string invoiceNumber)
    {
        var invoice = await _context.Invoices.Include(i=>i.InvoiceLineItems)
            .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
        return invoice;
    }
    public async Task<Invoice?> GetLastInvoiceByPrefixAsync(string prefix)
    {
        return await _context.Invoices
            .Where(i => i.InvoiceNumber.StartsWith(prefix))
            .OrderByDescending(i => i.InvoiceNumber)
            .FirstOrDefaultAsync();
    }
    public async Task<Invoice?> GetInvoiceByNumberAndSupplierAsync(string invoiceNumber, int supplierId)
    {
        return await _context.Invoices.
            FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber && i.SupplierId == supplierId);
    }

    public async Task<Invoice?> GetInvoiceNumberAsync(string Invoicenumber, int SupplierId)
    {
        return await _context.Invoices.Include(x => x.TaxDetails).Include(x => x.Supplier).
            ThenInclude(x => x.SupplierAddress).ThenInclude(x => x.Country).
            Include(x => x.Supplier).ThenInclude(x => x.MSICCode).
            Include(x => x.EInvoiceType).Include(i => i.Buyer).
            ThenInclude(x => x.Address).ThenInclude(x => x.Country).FirstOrDefaultAsync(i => i.InvoiceNumber == Invoicenumber && i.SupplierId ==SupplierId);
    }

    public async Task<List<Invoice>> GetInvoiceByInvoiceNumAsync(List<SendEmailDto> sendEmailDto)
    {
        var AllInvoice = await _context.Invoices.Include(x => x.TaxDetails).Include(x => x.Supplier).
            ThenInclude(x => x.SupplierAddress).ThenInclude(x => x.Country).
            Include(x => x.Supplier).ThenInclude(x => x.MSICCode).
            Include(x => x.EInvoiceType).Include(i => i.Buyer).
            ThenInclude(x => x.Address).ThenInclude(x => x.Country).ToListAsync();
        return  AllInvoice.Where(InvoiceData => sendEmailDto.Any
        (x => InvoiceData.InvoiceNumber == x.InvoiceNumber 
        && InvoiceData.SupplierId == x.SupplierNumber)).ToList();
        
    }
    public async Task<List<Invoice>> GetInvoiceByStatus()
    {
        return await _context.Invoices
            .Include(i => i.DocumentSubmissions)
                .ThenInclude(ds=>ds.DocumentDetails)
            .Where(i=>i.InvoiceLhdnStatus == "Submitted")
            .ToListAsync();
    }
    public async Task<InvoiceLineItem?> GetByInvoiceIdAsync(int id)
    {
        return await _context.InvoiceLineItems.Include(x => x.ClassificationCode).Where(x => x.InvoiceId == id).FirstOrDefaultAsync();
    }

    public async Task<DocumentSubmission?> GetSubmitedDocByInvoiceIdAsync(int id)
    {
        return await _context.DocumentSubmissions.FirstOrDefaultAsync(x => x.InvoiceId == id);

    }
}