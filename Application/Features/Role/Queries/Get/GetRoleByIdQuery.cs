using Application.Abstractions.Messaging;
using Domain.DTO.Role;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Queries.Get;
public sealed record GetRoleByIdQuery(Guid Id) : IQuery<ApplicationRoleDto>;