using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICurrencyRepository
    {
        Task<CurrencyCode?> GetByIdAsync(int id);
        IQueryable<CurrencyCode> Query();
        Task<List<CurrencyCode>> GetAllAsync();
        Task AddAsync(CurrencyCode classificationCode);
        void Update(CurrencyCode classificationCode);
        Task DeleteAsync(int id);
    }
}
