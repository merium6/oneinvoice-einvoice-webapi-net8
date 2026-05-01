using Application.Features.Invoice.Commands.Create.Dtos;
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
    public class InvoiceResponseErrorRepository : IInvoiceResponseErrorRepository
    {
        private readonly EInvoiceDbContext _context;
        public InvoiceResponseErrorRepository(EInvoiceDbContext context)
        {
            _context = context;
        }
        public async Task<InvoiceResponseError> MapError(InvoiceResponseError error, InvoiceResponseError? parent = null)
        {
            var entity = new InvoiceResponseError(
                  error.ErrorCode
                , error.ErrorMessage
                , error.ErrorMessageMS ?? null
                , error.PropertyName ?? null
                , error.PropertyPath
                );
            if (parent !=null)
            {
                entity.SetParent(parent);
            }
            if (error.InnerError != null && error.InnerError.Any())
            {
                entity.Children = new List<InvoiceResponseError>();
                foreach (var inner in error.InnerError)
                {
                    var childEntity =await MapError(inner, entity);
                    entity.AddChild(childEntity);
                }
            }
            return entity;
        }
        public async Task AddRangeAsync(IEnumerable<InvoiceResponseError> invoiceResponseErrors)
        {
            await _context.InvoiceResponseErrors.AddRangeAsync(invoiceResponseErrors);
        }

    }
}
