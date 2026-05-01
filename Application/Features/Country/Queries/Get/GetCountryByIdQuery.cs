using Application.Abstractions.Messaging;
using Domain.DTO.Country;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Queries.Get;

public sealed record GetCountryByIdQuery(int id) : IQuery<CountryDto>;

