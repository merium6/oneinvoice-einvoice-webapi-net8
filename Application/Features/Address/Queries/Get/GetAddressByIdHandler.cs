using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Queries.Get;
using AutoMapper;
using Domain.DTO.Address;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Queries.Get;

internal sealed class GetAddressByIdHandler : IQueryHandler<GetAddressByIdQuery, AddressDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAddressByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<AddressDto>> Handle(GetAddressByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var address = await _unitOfWork.Address.GetByIdAsync(request.Id);
            if (address == null)
                return Result.Failure<AddressDto>(new Error("Address.NotFound", "Address not found."));

            var addressDto = _mapper.Map<AddressDto>(address);
            return Result.Success(addressDto, "Address retrieved successfully.");
        }catch(Exception ex)
        {
            throw;
        }
    }
}
