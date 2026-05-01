using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.Interfaces
{
    public interface IInvoiceService
    {
        InvoiceResponseError MapError(InvoiceResponseError error, InvoiceResponseError? parent = null);
        void AddErrorToList(InvoiceResponseError root, List<InvoiceResponseError> list);
        Task<Result<T>> GetOrThrowIfNullAsync<T>(int? id, Func<int, Task<T?>> fetchFunc, string entityName) where T : class;
    }
}
