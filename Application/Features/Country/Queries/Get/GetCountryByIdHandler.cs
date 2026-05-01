using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.Country;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Queries.Get;

internal sealed class GetCountryByIdHandler : IQueryHandler<GetCountryByIdQuery,CountryDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetCountryByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<CountryDto>> Handle(GetCountryByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.Countries.GetByIdAsync(request.id);
        if (organization == null)
            return Result.Failure<CountryDto>(new Error("Country.NotFound", "Country not found."));

        var ConvertDto = _mapper.Map<CountryDto>(organization);
        return Result.Success(ConvertDto, "Country retrieved successfully.");
    }
}
