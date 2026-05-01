using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface ICountryRepository
    {
        Task<Country?> GetByIdAsync(int id);
        IQueryable<Country> Query();
        Task<List<Country>> GetAllAsync();
        Task AddAsync(Country classificationCode);
        void Update(Country classificationCode);
        Task DeleteAsync(int id);
    }
}
