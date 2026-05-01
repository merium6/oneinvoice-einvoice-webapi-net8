using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.EInvoiceTypeDto;
using Domain.DTO.MSICCategory;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Queries.Get;
internal sealed class GetMSICCategoryByIdHandler : IQueryHandler<GetMSICCategoryByIdQuery, MSICCategoryDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetMSICCategoryByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<MSICCategoryDto>> Handle(GetMSICCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.MSICCategories.GetByIdAsync(request.Id);

        if (category == null)
            return Result.Failure<MSICCategoryDto>(new Error("MSICCategory.NotFound", "MSIC Category not found."));

        var ConvertDto = _mapper.Map<MSICCategoryDto>(category);
        return Result.Success(ConvertDto, "MSIC Category retrieved successfully.");
    }
}