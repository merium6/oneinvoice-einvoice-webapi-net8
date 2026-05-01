using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IStateRepository
    {
        Task<State?> GetByIdAsync(int id);
        IQueryable<State> Query();
        Task<List<State>> GetAllAsync();
        Task AddAsync(State state);
        void Update(State state);
        Task DeleteAsync(int id);
        Task<List<State>> GetByCountryIdAsync(int countryId);
    }
}
