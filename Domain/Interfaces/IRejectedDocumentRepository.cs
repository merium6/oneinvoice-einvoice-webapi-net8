using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IRejectedDocumentRepository
{
    Task<RejectedDocument?> GetByIdAsync(int id);
    IQueryable<RejectedDocument> Query();
    Task<List<RejectedDocument>> GetAllAsync();
    Task AddAsync(RejectedDocument invoice);
    void Update(RejectedDocument invoice);
    Task DeleteAsync(int id);
}
