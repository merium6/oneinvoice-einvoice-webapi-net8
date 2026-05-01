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
internal sealed class GetMSICCodeByIdHandler : IQueryHandler<GetMSICCodeByIdQuery, MSCICodeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMSICCodeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<MSCICodeDto>> Handle(GetMSICCodeByIdQuery request, CancellationToken cancellationToken)
    {
        var msicCode = await _unitOfWork.MSICCodes.GetByIdAsync(request.Id);

        if (msicCode == null)
            return Result.Failure<MSCICodeDto>(new Error("MSICCode.NotFound", "MSIC Code not found."));

        var ConvertDto = _mapper.Map<MSCICodeDto>(msicCode);
        return Result.Success(ConvertDto, "MSIC Code retrieved successfully.");
    }
}