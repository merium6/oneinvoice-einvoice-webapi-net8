using Application.Abstractions.Messaging;
using Domain.DTO.State;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;

public sealed record GetAllStatesQuery(PaginationFilter Filter) : IQuery<PagedResult<StateDto>>;
