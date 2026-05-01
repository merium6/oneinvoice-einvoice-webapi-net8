using AutoMapper;
using Domain.DTO.State;
using Domain.Interfaces;
using Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;
public class GetStatesByCountryIdQueryHandler : IRequestHandler<GetStatesByCountryIdQuery, Result<List<StateDto>>>
{
    private readonly IStateRepository _stateRepository;
    private readonly IMapper _mapper;
    public GetStatesByCountryIdQueryHandler(IStateRepository stateRepository, IMapper mapper)
    {
        _stateRepository = stateRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<StateDto>>> Handle(GetStatesByCountryIdQuery request, CancellationToken cancellationToken)
    {
        var states = await _stateRepository.GetByCountryIdAsync(request.CountryId);
        var stateDto = _mapper.Map<List<StateDto>>(states);   
        return Result.Success(stateDto);
    }
}