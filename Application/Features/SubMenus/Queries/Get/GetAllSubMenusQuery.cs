using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Queries.Get;
public sealed record GetAllSubMenusQuery(PaginationFilter Filter) : IQuery<PagedResult<SubMenuDto>>;