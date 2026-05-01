using Application.Abstractions.Messaging;
using AutoMapper;
using Domain.DTO.UserCompany;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get
{
    public class GetRegCompanyHandler : IQueryHandler<GetRegCompanyQuery, List<UserCompanyDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMapper _mapper;
        public GetRegCompanyHandler(IUnitOfWork unitOfWork, IHttpContextAccessor contextAccessor, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = contextAccessor;
            _mapper = mapper;
        }

        public async Task<Domain.Shared.Result<List<UserCompanyDto>>> Handle(GetRegCompanyQuery request, CancellationToken cancellationToken)
        {
            // Get login User Id
            var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            if (userId == null)
            {
                return Result.Failure<List<UserCompanyDto>>(new Domain.Shared.Error("User.NotFound", "Failed to Get Login User"));
            }
            Guid Userguid = Guid.Parse(userId);
            // Get All Registor Company for User
            var GetCompany =await _unitOfWork.UserCompanies.GetByUserIdAsync(Userguid);
            if(GetCompany.Count == 0 )
            {
                return Result.Failure<List<UserCompanyDto>>(new Domain.Shared.Error("Company.NotFound", "The user is not linked to any registered company."));

            }
            var UserCompanyDto = _mapper.Map<List<UserCompanyDto>>(GetCompany);
            return  Result.Success(UserCompanyDto, "Company retrieved successfully.");

        }
    }
}