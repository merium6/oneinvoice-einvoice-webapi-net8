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
    public class PaymentModeRepository : IPaymentModeRepository
    {
        private readonly EInvoiceDbContext _context;
        public PaymentModeRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<PaymentMode?> GetByIdAsync(int id)
        {
            return await _context.PaymentModes
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<PaymentMode> Query()
        {
            return _context.PaymentModes.AsQueryable();
        }
        public async Task<List<PaymentMode>> GetAllAsync()
        {
            return await _context.PaymentModes
                .ToListAsync();
        }
        public async Task AddAsync(PaymentMode paymentMode)
        {
            await _context.PaymentModes.AddAsync(paymentMode);
        }
        public void Update(PaymentMode paymentMode)
        {
            _context.PaymentModes.Update(paymentMode);
        }
        public async Task DeleteAsync(int id)
        {
            var paymentMode = await _context.PaymentModes.FindAsync(id);
            if (paymentMode != null)
            {
                _context.PaymentModes.Remove(paymentMode);
            }
        }
    }
}
