using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Queries.Get;
using AutoMapper;
using Domain.DTO.State;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Queries.Get;

internal sealed class GetStateByIdHandler : IQueryHandler<GetStateByIdQuery, StateDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetStateByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<StateDto>> Handle(GetStateByIdQuery request, CancellationToken cancellationToken)
    {
        var state = await _unitOfWork.State.GetByIdAsync(request.Id);
        if (state == null)
            return Result.Failure<StateDto>(new Error("State.NotFound", "State not found."));

        var stateDto = _mapper.Map<StateDto>(state);    
        return Result.Success(stateDto, "States retrieved successfully.");
    }
}
