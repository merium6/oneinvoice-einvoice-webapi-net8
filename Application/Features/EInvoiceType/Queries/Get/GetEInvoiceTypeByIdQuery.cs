using Application.Abstractions.Messaging;
using Domain.DTO.EInvoiceTypeDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Queries.Get;

public sealed record GetEInvoiceTypeByIdQuery(int Id) : IQuery<EinvoiceTypeDto>; 
