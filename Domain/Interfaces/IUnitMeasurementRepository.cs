using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IUnitMeasurementRepository
    {
        Task<UnitMeasurement?> GetByIdAsync(int id);
        IQueryable<UnitMeasurement> Query();
        Task<List<UnitMeasurement>> GetAllAsync();
        Task AddAsync(UnitMeasurement classificationCode);
        void Update(UnitMeasurement classificationCode);
        Task DeleteAsync(int id);
    }
}
