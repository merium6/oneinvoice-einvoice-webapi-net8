using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface ISubMenuRepository
{
    Task<SubMenu?> GetByIdAsync(int id);
    IQueryable<SubMenu> Query();
    Task<List<SubMenu>> GetAllAsync();
    Task AddAsync(SubMenu subMenu);
    void UpdateAsync(SubMenu subMenu);
    Task DeleteAsync(int id);
}