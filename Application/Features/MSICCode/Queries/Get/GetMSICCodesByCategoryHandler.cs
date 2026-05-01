using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.MSCICode;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCode.Queries.Get;
internal sealed class GetMSICCodesByCategoryHandler : IQueryHandler<GetMSICCodesByCategoryQuery, List<MSCICodeDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMSICCodesByCategoryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<List<MSCICodeDto>>> Handle(GetMSICCodesByCategoryQuery request, CancellationToken cancellationToken)
    {
        var msicCodes = await _unitOfWork.MSICCodes.GetByCategoryIdAsync(request.CategoryId);

        if (msicCodes == null || !msicCodes.Any())
            return Result.Failure<List<MSCICodeDto>>(new Error("MSICCode.NotFound", "No MSIC Codes found for the given category."));

        var ConvertDto = _mapper.Map<List<MSCICodeDto>>(msicCodes);
        return Result.Success(ConvertDto, "MSIC Codes retrieved successfully.");
    }
}