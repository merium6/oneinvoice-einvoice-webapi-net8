using Application.Abstractions.Messaging;

using AutoMapper;
using Domain.DTO.Buyer;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Queries.Get.GetBuyerByTaxAndRegNo;

internal sealed class GetBuyerByTaxNumberHandler : IQueryHandler<GetBuyerByTaxNumberQuery, Domain.DTO.Buyer.BuyerDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetBuyerByTaxNumberHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<BuyerDto>> Handle(GetBuyerByTaxNumberQuery request, CancellationToken cancellationToken)
    {
        var Buyer = await _unitOfWork.Buyers.GetByTaxAndRegNumber(request.TaxNumber, request.RegistrationNumber);
       
        if (Buyer == null)
        {
           
            return Result.Failure<Domain.DTO.Buyer.BuyerDto>(new Error("Buyer.NotFound", "Buyer not found."));
        }
        else
        {
            var MapperData = _mapper.Map<Domain.DTO.Buyer.BuyerDto>(Buyer);
            return Result.Success(MapperData, "Buyer retrieved successfully. ");
        }
    }

}

