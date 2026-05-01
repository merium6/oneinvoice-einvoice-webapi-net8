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
    public class UnitMeasurementRepository : IUnitMeasurementRepository
    {
        private readonly EInvoiceDbContext _context;
        public UnitMeasurementRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<UnitMeasurement?> GetByIdAsync(int id)
        {
            return await _context.UnitMeasurements
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<UnitMeasurement> Query()
        {
            return _context.UnitMeasurements.AsQueryable();
        }
        public async Task<List<UnitMeasurement>> GetAllAsync()
        {
            return await _context.UnitMeasurements
                .ToListAsync();
        }
        public async Task AddAsync(UnitMeasurement unitMeasurement)
        {
            await _context.UnitMeasurements.AddAsync(unitMeasurement);
        }
        public void Update(UnitMeasurement unitMeasurement)
        {
            _context.UnitMeasurements.Update(unitMeasurement);
        }
        public async Task DeleteAsync(int id)
        {
            var unitMeasurement = await _context.UnitMeasurements.FindAsync(id);
            if (unitMeasurement != null)
            {
                _context.UnitMeasurements.Remove(unitMeasurement);
            }
        }
    }
}
