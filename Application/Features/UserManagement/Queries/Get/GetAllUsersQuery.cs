using Application.Abstractions.Messaging;
using Domain.DTO.ApplicationUser;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Queries.Get;
public sealed record GetAllUsersQuery(PaginationFilter Filter) : IQuery<PagedResult<ApplicationUserDto>>;