using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using Application.Abstractions;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.EmailTemplate;
using Application.Common.Interfaces;
using Application.Abstractions.ThirdParty.LhdnService;
using Microsoft.Extensions.Configuration;
using Application.Features.Invoice.Queries.GetInvoiceDetailsQuery.Dtos;

namespace Application.Features.Authentication.Commands.Login;
internal sealed class LoginCommandHandler : ICommandHandler<LoginCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtProvider _jwtTokenGenerator;
   

    public LoginCommandHandler(IUnitOfWork unitOfWork, IJwtProvider jwtTokenGenerator)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<Result> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
       
    // 🔹 Check if User Exists
    var user = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user is null)
        {
            return Result.Failure(new Error("Login.InvalidCredentials", "Invalid email or password."));
        }

        // 🔹 Verify Password
        bool passwordVerification = PasswordManager.ValidatePassword(user.Email, request.Password,user.Salt,user.PasswordHash);
    if (!passwordVerification)
        {
            return Result.Failure(new Error("Login.InvalidCredentials", "Invalid email or password."));
        }

        // 🔹 Generate JWT Token
        string token = _jwtTokenGenerator.GenerateToken(user);

        return Result.Success(new string(token), "Login successful.");
    }
   

}