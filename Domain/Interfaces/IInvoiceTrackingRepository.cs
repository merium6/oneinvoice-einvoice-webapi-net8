using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IInvoiceTrackingRepository
    {
        Task<InvoiceTracking?> GetByIdAsync(int id);
        Task<List<InvoiceTracking>> GetAllAsync();
        Task AddAsync(InvoiceTracking classificationCode);
        void Update(InvoiceTracking classificationCode);
        Task DeleteAsync(int id);
        Task<InvoiceTracking?> GetInvoiceByNumberAndSupplierAsync(string invoiceNumber, int supplierId);
        Task<List<InvoiceTracking>> GetInvoiceByStatus();
    }
}
