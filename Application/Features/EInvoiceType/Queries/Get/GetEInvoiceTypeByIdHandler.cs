using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.EInvoiceTypeDto;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Queries.Get;

internal sealed class GetEInvoiceTypeByIdHandler : IQueryHandler<GetEInvoiceTypeByIdQuery,EinvoiceTypeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _Mapper;

    public GetEInvoiceTypeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _Mapper = mapper;
    }

    public async Task<Result<EinvoiceTypeDto>> Handle(GetEInvoiceTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.EInvoiceType.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<EinvoiceTypeDto>(new Error("EinvoiceType.NotFound", "EInvoice Type not found."));

        var ConvertDto = _Mapper.Map<EinvoiceTypeDto>(organization);
        return Result.Success(ConvertDto, "EInvoiceType retrieved successfully.");
    }
}
