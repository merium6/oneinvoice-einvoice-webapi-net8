using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Queries.Get;

//public sealed record GetAllMenusQuery() : IQuery<List<Menu>>;

public sealed record GetAllMenusQuery(PaginationFilter Filter) : IQuery<PagedResult<MenuDto>>;
