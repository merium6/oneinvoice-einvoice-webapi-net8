using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceNumber;

public sealed record GetInvoiceNumberQuery(int Id) : IQuery<Domain.Entities.Invoice>;
