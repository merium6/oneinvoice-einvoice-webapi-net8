using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.Create.Dtos
{
    public class InvoiceResponseErrorDto
    {
        public string? PropertyName { get; set; }
        public string? PropertyPath { get; set; }
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;  // "error" field
        public string? ErrorMessageMS { get; set; }
        public List<InvoiceResponseErrorDto> InnerError { get; set; }

        //
        public int? ParentErrorId { get; set; }  // Self-referencing foreign key for nested errors
        public InvoiceResponseError? ParentError { get; set; }  // Navigation property to the parent error

        public ICollection<InvoiceResponseError> Children { get; set; }
    }
}
