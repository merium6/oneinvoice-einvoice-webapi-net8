using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class InvoiceTrackingRepository : IInvoiceTrackingRepository
    {
        private readonly EInvoiceDbContext _context;
        public InvoiceTrackingRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<InvoiceTracking?> GetByIdAsync(int id)
        {
            return await _context.InvoiceTrackings
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<InvoiceTracking> Query()
        {
            return _context.InvoiceTrackings.AsQueryable();
        }
        public async Task<List<InvoiceTracking>> GetAllAsync()
        {
            return await _context.InvoiceTrackings
                .ToListAsync();
        }
        public async Task AddAsync(InvoiceTracking invoiceTracking)
        {
            await _context.InvoiceTrackings.AddAsync(invoiceTracking);
        }
        public void Update(InvoiceTracking invoiceTracking)
        {
            _context.InvoiceTrackings.Update(invoiceTracking);
        }
        public async Task DeleteAsync(int id)
        {
            var invoiceTracking = await _context.InvoiceTrackings.FindAsync(id);
            if (invoiceTracking != null)
            {
                _context.InvoiceTrackings.Remove(invoiceTracking);
            }
        }
        public async Task<InvoiceTracking?> GetInvoiceByNumberAndSupplierAsync(string invoiceNumber, int supplierId)
        {
            return await _context.InvoiceTrackings.
                FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber && i.SupplierId == supplierId);
        }
        public async Task<List<InvoiceTracking>> GetInvoiceByStatus()
        {
            return await _context.InvoiceTrackings
                .Include(it => it.Invoice)
                .ThenInclude(i => i.DocumentSubmissions)
                .Where(it => it.Invoice.InvoiceLhdnStatus == "Submitted").ToListAsync();
                //.Where(i => i.InvoiceLhdnStatus == "Submitted").ToListAsync();
        }
    }
}
