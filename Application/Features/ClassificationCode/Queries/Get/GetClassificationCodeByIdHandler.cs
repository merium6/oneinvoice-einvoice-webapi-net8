using Application.Abstractions.Messaging;
using Application.Features.Organizations.Queries.Get;
using AutoMapper;
using Domain.DTO.ClassificationCode;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Queries.Get;
internal sealed class GetClassificationCodeByIdHandler : IQueryHandler<GetClassificationCodeByIdQuery, ClassificationCodeDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetClassificationCodeByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ClassificationCodeDto>> Handle(GetClassificationCodeByIdQuery request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.ClassificationCode.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure<ClassificationCodeDto>(new Error("ClassificationCode.NotFound", "ClassificationCode not found."));

        var ConvertDto = _mapper.Map<ClassificationCodeDto>(organization);
        return Result.Success(ConvertDto, "Classification retrieved successfully.");
    }

}
