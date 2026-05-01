using Application.Abstractions.Messaging;
using Domain.DTO.UserCompany;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;

public sealed record GetRegCompanyQuery() : IQuery<List<UserCompanyDto>>;
