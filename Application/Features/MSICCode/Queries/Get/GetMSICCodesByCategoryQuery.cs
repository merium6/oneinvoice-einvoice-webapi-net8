using Application.Abstractions.Messaging;
using Domain.DTO.MSCICode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Queries.Get;
public sealed record GetMSICCodesByCategoryQuery(int CategoryId) : IQuery<List<MSCICodeDto>>;