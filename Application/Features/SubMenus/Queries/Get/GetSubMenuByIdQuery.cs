using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.SubMenus.Queries.Get;

public sealed record GetSubMenuByIdQuery(int Id) : IQuery<SubMenuDto>;