using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.Currency;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Queries.Get;

internal sealed class GetCurrencyByIdHandler : IQueryHandler<GetCurrencyByIdQuery, CurrencyCodeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetCurrencyByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CurrencyCodeDto>> Handle(GetCurrencyByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.Currency.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<CurrencyCodeDto>(new Error("Currency.NotFound", "Currency not found."));

        var ConvertDto = _mapper.Map<CurrencyCodeDto>(organization);
        return Result.Success(ConvertDto, "Currency retrieved successfully.");
    }
}
