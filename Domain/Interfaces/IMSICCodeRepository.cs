using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IMSICCodeRepository
{
    Task<MSICCode?> GetByIdAsync(int id);
    Task<List<MSICCode>> GetAllAsync();
    IQueryable<MSICCode> Query();
    Task<List<MSICCode>> GetByCategoryIdAsync(int categoryId);
    Task AddAsync(MSICCode msicCode);
    void Update(MSICCode msicCode);
    Task DeleteAsync(int id);
    Task<MSICCode?> FirstOrDefaultAsync(Expression<Func<MSICCode, bool>> predicate);
}