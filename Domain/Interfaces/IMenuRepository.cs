using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IMenuRepository
{
    Task<Menu?> GetByIdAsync(int id);
    IQueryable<Menu> Query();
    Task<List<Menu>> GetAllAsync();
    Task AddAsync(Menu menu);
    void UpdateAsync(Menu menu);
    Task DeleteAsync(int id);
}