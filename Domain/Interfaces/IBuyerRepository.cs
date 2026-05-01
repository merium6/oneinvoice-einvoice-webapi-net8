using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IBuyerRepository
{
    Task<Buyer?> GetByIdAsync(int id);
    IQueryable<Buyer> Query();
    Task<List<Buyer>> GetAllAsync();
    Task AddAsync(Buyer buyer);
    void Update(Buyer buyer);
    Task DeleteAsync(int id);
    Task<Buyer?> GetByTinAsync(string tin);
    Task<Buyer> GetByTaxAndRegNumber (string tax, string regNumber);
    Task DeleteByTaxAndRegNumber (string taxNumber, string regNumber);
}