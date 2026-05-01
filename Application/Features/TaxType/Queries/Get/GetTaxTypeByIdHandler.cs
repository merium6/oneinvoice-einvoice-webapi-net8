using Application.Abstractions.Messaging;
using Application.Features.State.Queries.Get;
using AutoMapper;
using Domain.DTO.TaxType;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Queries.Get;

internal sealed class GetTaxTypeByIdHandler : IQueryHandler<GetTaxTypeByIdQuery, TaxTypeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetTaxTypeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<TaxTypeDto>> Handle(GetTaxTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.TaxType.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<TaxTypeDto>(new Error("TaxType.NotFound", "TaxType not found."));

        var taxtypeDto = _mapper.Map<TaxTypeDto>(organization); 
        return Result.Success(taxtypeDto, "Taxtype retrieved successfully.");
    }
}
