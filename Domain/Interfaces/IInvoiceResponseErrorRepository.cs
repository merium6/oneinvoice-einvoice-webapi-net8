using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IInvoiceResponseErrorRepository
    {
        Task<InvoiceResponseError> MapError(InvoiceResponseError error, InvoiceResponseError? parent = null);
        Task AddRangeAsync(IEnumerable<InvoiceResponseError> invoiceResponseErrors);
    }
}
