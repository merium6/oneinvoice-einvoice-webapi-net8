using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;
public interface IInvoiceLineItemRepository
{
    Task<InvoiceLineItem?> GetByIdAsync(int id);
    Task<InvoiceLineItem?> GetByInvoiceIdAsync(int id);
    IQueryable<InvoiceLineItem> Query();
    Task<List<InvoiceLineItem>> GetAllAsync();
    Task AddAsync(InvoiceLineItem invoiceLineItem);
    void Update(InvoiceLineItem invoiceLineItem);
    Task DeleteAsync(int id);
}