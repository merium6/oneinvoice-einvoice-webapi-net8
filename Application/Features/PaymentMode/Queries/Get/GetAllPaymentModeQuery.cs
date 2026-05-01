using Application.Abstractions.Messaging;
using Domain.DTO.PaymentMode;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Queries.Get;

public sealed record GetAllPaymentModeQuery(PaginationFilter Filter) : IQuery<PagedResult<PaymentModeDto>>;
