using Domain.DTO.State;
using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;

public record GetStatesByCountryIdQuery(int CountryId) : IRequest<Result<List<StateDto>>>;
