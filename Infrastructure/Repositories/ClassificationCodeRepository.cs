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
    public class ClassificationCodeRepository : IClassificationCodeRepository
    {
        private readonly EInvoiceDbContext _context;
        public ClassificationCodeRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<ClassificationCode?> GetByIdAsync(int id)
        {
            return await _context.ClassificationCodes
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<ClassificationCode> Query()
        {
            return _context.ClassificationCodes.AsQueryable();
        }
        public async Task<List<ClassificationCode>> GetAllAsync()
        {
            return await _context.ClassificationCodes
                .ToListAsync();
        }
        public async Task AddAsync(ClassificationCode classificationCode)
        {
            await _context.ClassificationCodes.AddAsync(classificationCode);
        }
        public void Update(ClassificationCode classificationCode)
        {
             _context.ClassificationCodes.Update(classificationCode);
        }
        public async Task DeleteAsync(int id)
        {
            var classificationCode = await _context.ClassificationCodes.FindAsync(id);
            if (classificationCode!=null)
            {
                _context.ClassificationCodes.Remove(classificationCode);
            }
        }
    }
}
