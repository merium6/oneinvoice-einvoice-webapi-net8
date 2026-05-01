using Application.Abstractions.Messaging;
using Application.Common.Extensions;
using AutoMapper;
using Domain.DTO.ApplicationUser;
using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Queries.Get;
internal sealed class GetAllUsersHandler : IQueryHandler<GetAllUsersQuery, PagedResult<ApplicationUserDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public GetAllUsersHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<PagedResult<ApplicationUserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = _unitOfWork.Users.Query(); // IQueryable<User>

        // ✅ 1. Apply filtering
        query = query.ApplyFiltering(filter.Search, u => u.FullName, u => u.Email, u => u.Designation);

        // ✅ 2. Apply sorting (Default: "CreatedAt")
        string sortColumn = !string.IsNullOrWhiteSpace(filter.SortColumn) ? filter.SortColumn : "CreatedAt";
        query = query.ApplySorting(sortColumn, filter.SortOrder == SortOrder.Desc ? "desc" : "asc");

        // ✅ 3. Return all results if requested
        if (filter.GetAllResults)
        {
            var allUsers = await query.ToListAsync(cancellationToken);
            var allUsersDto = _mapper.Map<List<ApplicationUserDto>>(allUsers);
            return Result.Success(new PagedResult<ApplicationUserDto>(allUsersDto, 1, allUsers.Count, allUsers.Count), "All users retrieved successfully.");
        }

        // ✅ 4. Apply pagination
        var pagedResult = await query.ApplyPaginationAsync(filter.PageNumber, filter.PageSize, cancellationToken);
        var pagedResultDto = _mapper.Map<PagedResult<ApplicationUserDto>>(pagedResult); 
        return Result.Success(pagedResultDto, "Users retrieved successfully.");
    }
}