using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Menus.Queries.Get;

public sealed record GetMenuByIdQuery(int Id) : IQuery<MenuDto>;
