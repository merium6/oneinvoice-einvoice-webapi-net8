using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IDocumentSubmissionRepository
{
    Task<DocumentSubmission?> GetByIdAsync(int id);
    IQueryable<DocumentSubmission> Query();
    Task<List<DocumentSubmission>> GetAllAsync();
    Task AddAsync(DocumentSubmission invoice);
    void Update(DocumentSubmission invoice);
    Task DeleteAsync(int id);
}
