using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.ApplicationUser;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Queries.Get;
internal sealed class GetUserByIdHandler : IQueryHandler<GetUserByIdQuery, ApplicationUserDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetUserByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ApplicationUserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(request.Id);

        if (user == null)
            return Result.Failure<ApplicationUserDto>(new Error("User.NotFound", "User not found."));

        var userDto = _mapper.Map<ApplicationUserDto>(user);
        return Result.Success(userDto, "User retrieved successfully.");
    }
}
