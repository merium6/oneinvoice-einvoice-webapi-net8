using Application.Abstractions.Messaging;
using Application.Common;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Authentication.Commands.ResetPassword
{
    public class ResetPasswordHandler : ICommandHandler<ResetPasswordCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ResetPasswordHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var encyrptcode = EncryptionHelper.Encrypt(request.OtpToken);
                var data = await _unitOfWork.Users.GetByOTPCodeAsynce(encyrptcode);
                if (data == null)
                {
                    return Result.Failure(new Error("Login.OtpToken", "Invalid OtpToken! "));
                }
                var currentDatetime = DateTime.UtcNow;
                if (data.OTPExpiryTime < currentDatetime)
                {
                    return Result.Failure(new Error("Login.OtpToken", "OptToken Expire.Reqeust for new OtpToken"));
                }
                if (data.IsUsed)
                {
                    return Result.Failure(new Error("Login.OtpToken", "OptToken Used.Reqeust for new OtpToken"));
                }
                var ExistUser = await _unitOfWork.Users.GetByEmailAsynce(data.Email);
                if (ExistUser == null)
                {
                    return Result.Failure(new Error("Login.InvalidCredentials", "Invalid email or User Not Found"));
                }

                var passwordResult = PasswordManager.CreatePasswordHash(ExistUser.UserName, request.Password);

                    ExistUser.PasswordHash = passwordResult.HashedPassword;
                    ExistUser.Update(ExistUser.FullName, ExistUser.Designation, ExistUser.Email, passwordResult.Salt, passwordResult.CipherHeader, ExistUser.IsActive, ExistUser.IsDeleted);
                    await ExistUser.OTPUpdate(ExistUser.OtpCode, ExistUser.OTPExpiryTime, true);
                    _unitOfWork.Users.UpdateAsync(ExistUser);
                    await _unitOfWork.SaveChangesAsync();
                 
                    return Result.Success("password Change Successfully");


            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
