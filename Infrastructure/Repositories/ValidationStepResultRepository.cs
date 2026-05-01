using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class ValidationStepResultRepository : IValidationStepResultRepository
    {
        private readonly EInvoiceDbContext _context;
        public ValidationStepResultRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<ValidationStepResult?> GetByIdAsync(int id)
        {
            return await _context.ValidationStepResults
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<ValidationStepResult> Query()
        {
            return _context.ValidationStepResults.AsQueryable();
        }
        public async Task<List<ValidationStepResult>> GetAllAsync()
        {
            return await _context.ValidationStepResults
                .ToListAsync();
        }
        public async Task AddAsync(ValidationStepResult validationStepResult)
        {
            await _context.ValidationStepResults.AddAsync(validationStepResult);
        }
        public void Update(ValidationStepResult validationStepResult)
        {
            _context.ValidationStepResults.Update(validationStepResult);
        }
        public async Task DeleteAsync(int id)
        {
            var validationStepResult = await _context.ValidationStepResults.FindAsync(id);
            if (validationStepResult != null)
            {
                _context.ValidationStepResults.Remove(validationStepResult);
            }
        }
        public async Task AddRangeAsync(IEnumerable<ValidationStepResult> validationStepResults)
        {
            await _context.ValidationStepResults.AddRangeAsync(validationStepResults);
        }
    }
}
