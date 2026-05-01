using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Queries.Get;
using AutoMapper;
using Domain.DTO.PaymentMode;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.PaymentMode.Queries.Get;

internal sealed class GetPaymentModeByIdHandler : IQueryHandler<GetPaymentModeByIdQuery, PaymentModeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetPaymentModeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PaymentModeDto>> Handle(GetPaymentModeByIdQuery request, CancellationToken cancellationToken)
    {
        var paymentMode = await _unitOfWork.PaymentMode.GetByIdAsync(request.Id);
        if (paymentMode == null)
            return Result.Failure<PaymentModeDto>(new Error("PaymentMode.NotFound", "Payment mode Type not found."));

        var paymentModeDto = _mapper.Map<PaymentModeDto>(paymentMode);
        return Result.Success(paymentModeDto, "Payment mode retrieved successfully.");
    }
}
