using Application.Abstractions.Messaging;
using Domain.DTO.TaxType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Queries.Get;

public sealed record GetTaxTypeByIdQuery(int Id) : IQuery<TaxTypeDto>;
