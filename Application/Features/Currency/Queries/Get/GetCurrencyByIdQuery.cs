using Application.Abstractions.Messaging;
using Domain.DTO.Currency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Queries.Get;

public sealed record GetCurrencyByIdQuery(int Id) : IQuery<CurrencyCodeDto>;
