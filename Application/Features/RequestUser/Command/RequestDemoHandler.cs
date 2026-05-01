using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Messaging;
using Application.Features.RequestUser.Command;
using Domain.Interfaces;
using Domain.Entities;
using Application.Common.EmailTemplate;
using Microsoft.Extensions.Configuration;

namespace Application.Features.RequestUser.Command;

    internal sealed class RequestDemoHandler  : ICommandHandler<RequestDemoCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISendEmail _sendEmail;
    private readonly IConfiguration _configuration;

    public RequestDemoHandler(IUnitOfWork unitOfWork, ISendEmail sendEmail, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _sendEmail = sendEmail;
        _configuration = configuration;
    }

    public async Task<Result> Handle(RequestDemoCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var demoRequestUser = new DemoRequestUser(
                request.FullName,
                request.PhoneNo,
                request.CompanyName,
                request.CountryName,
                request.OfficalEmail,
                request.UserRole,
                request.Help,
                request.DemoDateTime
            );
            await _unitOfWork.IDemoRequestUser.AddAsync(demoRequestUser);
            await _unitOfWork.SaveChangesAsync();

            var emailTemplate = EmailTemplate.DemoRequest(request.FullName,request.OfficalEmail,
                request.CountryName,request.CompanyName,request.UserRole,request.Help,request.PhoneNo,request.DemoDateTime);
            var EmailAddress = _configuration["EmailAddress:SaleStaff"];
            await _sendEmail.SendEmailAsync(EmailAddress, emailTemplate.EmailSubject, emailTemplate.EmailBody);
            return Result.Success(true);
        }
        catch (Exception ex)
        {
            throw;
        }
        
        }
}
