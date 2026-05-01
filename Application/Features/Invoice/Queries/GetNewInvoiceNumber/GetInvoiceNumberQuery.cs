using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetNewInvoiceNumber;
public record GetNewInvoiceNumberQuery() : IRequest<Result<string>>;