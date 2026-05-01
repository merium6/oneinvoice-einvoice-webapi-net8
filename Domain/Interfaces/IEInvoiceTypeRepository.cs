using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IEInvoiceTypeRepository
    {
        Task<EInvoiceType?> GetByIdAsync(int id);
        IQueryable<EInvoiceType> Query();
        Task<List<EInvoiceType>> GetAllAsync();
        Task AddAsync(EInvoiceType classificationCode);
        void Update(EInvoiceType classificationCode);
        Task DeleteAsync(int id);
    }
}
