using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IClassificationCodeRepository
    {
        Task<ClassificationCode?> GetByIdAsync(int id);
        IQueryable<ClassificationCode> Query();
        Task<List<ClassificationCode>> GetAllAsync();
        Task AddAsync(ClassificationCode classificationCode);
        void Update(ClassificationCode classificationCode);
        Task DeleteAsync(int id);
        
    }
}
