using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IMSICCategoryRepository
{
    Task<MSICCategory?> GetByIdAsync(int id);
    Task<List<MSICCategory>> GetAllAsync();
    IQueryable<MSICCategory> Query();
    Task AddAsync(MSICCategory msicCategory);
    void Update(MSICCategory msicCategory);
    Task DeleteAsync(int id);

    // ✅ New method to check if MSIC Category is in use
    Task<bool> AnyAsync(Expression<Func<MSICCode, bool>> predicate);
}