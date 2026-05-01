using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ITaxTypeRepository
    {
        Task<TaxType?> GetByIdAsync(int id);
        IQueryable<TaxType> Query();
        Task<List<TaxType>> GetAllAsync();
        Task AddAsync(TaxType classificationCode);
        void Update(TaxType classificationCode);
        Task DeleteAsync(int id);
    }
}
