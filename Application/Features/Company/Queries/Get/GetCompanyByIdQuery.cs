using Application.Abstractions.Messaging;
using Domain.DTO.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
public sealed record GetCompanyByIdQuery(int Id) : IQuery<CompanyDto>;