
using Domain.DTO.EmailDto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice?> GetAllByIdAsync(int id);
    IQueryable<Invoice> Query();
    Task<Invoice?> GetByAnyAsync(int? invoiceId, string? invoiceNumber, string? uuid);
    Task<List<Invoice>> GetAllAsync();
    Task AddAsync(Invoice invoice);
    void Update(Invoice invoice);
    Task DeleteAsync(int id);
    Task<Invoice> GetInvoicesByUserAsync(List<int> companyId);
    Task<Invoice> GetInvoiceByInvoiceNumberAsync(string invoiceNumber);
    Task<Invoice?> GetLastInvoiceByPrefixAsync(string prefix);
    Task<Invoice?> GetInvoiceNumberAsync(string invoiceNumber,int SupplierId);
    Task<List<Invoice>> GetInvoiceByInvoiceNumAsync(List<SendEmailDto> sendEmailDto);
    Task<Invoice?> GetInvoiceByNumberAndSupplierAsync(string invoiceNumber, int supplierId);
    Task<List<Invoice>> GetInvoiceByStatus();
    Task<InvoiceLineItem?> GetByInvoiceIdAsync(int id);
    Task<DocumentSubmission?> GetSubmitedDocByInvoiceIdAsync(int id);


}