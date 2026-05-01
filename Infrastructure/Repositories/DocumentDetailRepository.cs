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
    public class DocumentDetailRepository : IDocumentDetailRepository
    {
        private readonly EInvoiceDbContext _context;
        public DocumentDetailRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<DocumentDetail?> GetByIdAsync(int id)
        {
            return await _context.DocumentDetails
                .FirstOrDefaultAsync(cc => cc.Id == id);
        }
        public IQueryable<DocumentDetail> Query()
        {
            return _context.DocumentDetails.AsQueryable();
        }
        public async Task<List<DocumentDetail>> GetAllAsync()
        {
            return await _context.DocumentDetails
                .ToListAsync();
        }
        public async Task AddAsync(DocumentDetail documentDetail)
        {
            await _context.DocumentDetails.AddAsync(documentDetail);
        }
        public void Update(DocumentDetail documentDetail)
        {
            _context.DocumentDetails.Update(documentDetail);
        }
        public async Task DeleteAsync(int id)
        {
            var documentDetail = await _context.DocumentDetails.FindAsync(id);
            if (documentDetail != null)
            {
                _context.DocumentDetails.Remove(documentDetail);
            }
        }
        public async Task<DocumentDetail?> GetByUuIdAsync(string uuId)
        {
            return await _context.DocumentDetails.Include(dd=>dd.DocumentSubmission)
                .ThenInclude(ds=>ds.Invoice)
                .Where(dd => dd.Uuid == uuId).FirstOrDefaultAsync();
        }
        public async Task<List<DocumentDetail>> GetByDocumentSubmissionId(int documentSubmissionId)
        {
            return await _context.DocumentDetails
                .Include(dd=>dd.ValidationStepResults)
                //.ThenInclude(vsr=>vsr)
                .Where(dd => dd.DocumentSubmissionId == documentSubmissionId)
                .ToListAsync();
        }
    }
}
