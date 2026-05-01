using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceByInvoiceNumber;

public sealed record GetInvoiceDetailsBYInvoiceNumberQuery(string InvoiceNumber,int SupplierId) : IQuery<byte[]>;
