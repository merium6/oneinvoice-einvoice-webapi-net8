using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IValidationStepResultRepository
    {
        Task<ValidationStepResult?> GetByIdAsync(int id);
        IQueryable<ValidationStepResult> Query();
        Task<List<ValidationStepResult>> GetAllAsync();
        Task AddAsync(ValidationStepResult classificationCode);
        void Update(ValidationStepResult classificationCode);
        Task DeleteAsync(int id);
        Task AddRangeAsync(IEnumerable<ValidationStepResult> validationStepResults);
    }
}
