using Application.Abstractions.Messaging;
using Domain.DTO.OrganizationDto;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Queries.Get;
public sealed record GetOrganizationByIdQuery(int Id) : IQuery<OrganizatonDto>;