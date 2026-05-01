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
    public class InvoiceLogRepository : IInvoiceLogRepository
    {
        private readonly EInvoiceDbContext _context;
        public InvoiceLogRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(InvoiceLog invoiceLog)
        {
            await _context.AddAsync(invoiceLog);    
        }

        public async Task<List<InvoiceLog>> GetAllAsynce()
        {
           return await _context.InvoiceLogs.ToListAsync();
        }

        public async Task<InvoiceLog?> GetByIdAsync(int id)
        {
          return await _context.InvoiceLogs.FirstOrDefaultAsync(x => x.Id == id); 
        }
    }
}
