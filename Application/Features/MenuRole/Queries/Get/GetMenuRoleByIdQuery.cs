using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
public sealed record GetMenuRoleByIdQuery(int Id) : IQuery<MenuRoleDto>;
