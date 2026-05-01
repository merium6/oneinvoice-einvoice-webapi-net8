using Application.Abstractions.Messaging;
using Application.Common.EmailTemplate;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Contactus
{
    public class ContactUsHandler : ICommandHandler<ContactUsCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;
        private readonly ISendEmail _sendEmail;

        public ContactUsHandler(IUnitOfWork unitOfWork, IConfiguration configuration, ISendEmail sendEmail)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _sendEmail = sendEmail;
        }

        public async Task<Result> Handle(ContactUsCommand request, CancellationToken cancellationToken)
        {

            var Data = new ContactUs(
                request.FirstName,
                request.LastName,
                request.PhoneNumber,
                request.Email,
                request.Message);

            await _unitOfWork.ContactUs.Create(Data);
            await _unitOfWork.SaveChangesAsync();
            var emailTemplate = EmailTemplate.ContactUs(request.FirstName,request.LastName,request.Email,request.PhoneNumber,request.Message);
            var EmailAddress = _configuration["EmailAddress:SupportStaff"];
            await _sendEmail.SendEmailAsync(EmailAddress, emailTemplate.EmailSubject, emailTemplate.EmailBody);
            return Result.Success(true);
        }
    }
}
