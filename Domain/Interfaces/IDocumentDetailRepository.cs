using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IDocumentDetailRepository
{
    Task<DocumentDetail?> GetByIdAsync(int id);
    IQueryable<DocumentDetail> Query();
    Task<List<DocumentDetail>> GetAllAsync();
    Task AddAsync(DocumentDetail classificationCode);
    void Update(DocumentDetail classificationCode);
    Task DeleteAsync(int id);
    Task<DocumentDetail?> GetByUuIdAsync(string uuId);
    Task<List<DocumentDetail>> GetByDocumentSubmissionId(int documentSubmissionId);
}
