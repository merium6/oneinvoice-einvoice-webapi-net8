using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(int id);
        IQueryable<Address> Query();
        Task<List<Address>> GetAllAsync();
        Task AddAsync(Address classificationCode);
        void Update(Address classificationCode);
        Task DeleteAsync(int id);
    }
}
