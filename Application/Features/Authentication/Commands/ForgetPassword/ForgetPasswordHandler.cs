using Application.Abstractions.Messaging;
using Application.Common;
using Application.Common.EmailTemplate;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Authentication.Commands.ForgetPassword
{
    internal class ForgetPasswordHandler : ICommandHandler<ForgetPasswordCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISendEmail _sendEmail;
        private readonly IConfiguration _configuration;
        public ForgetPasswordHandler(IUnitOfWork unitOfWork, ISendEmail sendEmail, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _sendEmail = sendEmail;
            _configuration = configuration;
        }

        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var ExistUser = await _unitOfWork.Users.GetByEmailAsynce(request.Email);
                if (ExistUser == null)
                {
                    return Result.Failure(new Error("Login.InvalidCredentials", "Invalid email or User Not Found"));
                }
                var RandomPassword = RandomPasswordHelper.RandomPassword();

                var ExpireTime = await ExpireDateTime();

                await ExistUser.OTPUpdate(RandomPassword.EncryptCode, ExpireTime, false);
                _unitOfWork.Users.UpdateAsync(ExistUser);
                await _unitOfWork.SaveChangesAsync();

                var emailTemplate = EmailTemplate.ForgetPassword(RandomPassword.OtpCode);
                await _sendEmail.SendEmailAsync(request.Email, emailTemplate.EmailSubject, emailTemplate.EmailBody);
                return Result.Success(true);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        private async Task<DateTime> ExpireDateTime()
        {
            var CurrentTime = DateTime.UtcNow;
            int SxpireTime = int.Parse(_configuration.GetSection("TokenExpire:ForgetPasswordTokenExpire").Value);
            return CurrentTime.AddMinutes(SxpireTime);
        }
    }
}
