using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IPaymentModeRepository
    {
        Task<PaymentMode?> GetByIdAsync(int id);
        IQueryable<PaymentMode> Query();
        Task<List<PaymentMode>> GetAllAsync();
        Task AddAsync(PaymentMode paymentMode);
        void Update(PaymentMode paymentMode);
        Task DeleteAsync(int id);
    }
}
