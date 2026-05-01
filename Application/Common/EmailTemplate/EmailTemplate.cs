using Application.Abstractions.ThirdParty.LhdnService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.EmailTemplate
{
    public static class EmailTemplate
    {
        public static EmailTemplateDTO ForgetPassword(string password)
        {
            var emailBody = $@"
                      <h2>Welcome to <strong>EInvoice</strong>!</h2>
                      <p>We're glad to have you on board.</p>
                      <p><strong>Your password reset code is:</strong> <span style='color: #2c3e50; font-size: 18px;'>{password}</span></p>
                      <p>This code will expire in <strong>5 minutes</strong>. Please use it promptly to reset your password.</p>
                      <br/>
                      <p>If you didn't request this code, you can safely ignore this email.</p>
                      <p>— The Ienvoice Team</p>
                      ";
            return new EmailTemplateDTO
            {
                EmailBody = emailBody,
                EmailSubject = "Forget Password"
            };
        }
        public static EmailTemplateDTO DemoRequest(string fullName,string officalEmail,string countryName
            ,string companyName,string userRole,string helpMessage,string phoneNo,DateTime? DemoDateTime)
        {
            var emailBody = $@"
                               <p>Hello Sales Team,</p>
                               
                               <p>You have received a new demo request through the <strong>OneInvoice</strong> system.</p>
                               
                               <p>
                               🔹 <strong>Name:</strong> {fullName}<br/>
                               🔹 <strong>Company:</strong> {companyName}<br/>
                               🔹 <strong>Email:</strong> {officalEmail}<br/>
                               🔹 <strong>Phone:</strong> {phoneNo}<br/>
                               🔹 <strong>Preferred Date/Time for Demo:</strong> {DemoDateTime}<br/>
                               🔹 <strong>Inquiry Type:</strong> {helpMessage}<br/>
                               🔹 <strong>Message / Remarks If any:</strong><br/>
                               <span style='margin-left: 20px; padding: 10px; background-color: #f9f9f9; display: block; border-left: 4px solid #2c3e50;'>{userRole}</span>
                               </p>
                               
                               <p>Please follow up with the client to schedule the demo and provide an overview of the OneInvoice system.</p>
                               
                               <p>Thank you,<br/>
                               OneInvoice System</p>
                               ";


            return new EmailTemplateDTO
            {
                EmailBody = emailBody,
                EmailSubject = $"Demo Request -({fullName}/{companyName})"
            };
        }
        public static EmailTemplateDTO ContactUs(string firstName, string lastName, string email, string phone, string message)
        {
            var emailBody = $@"
                               <p>Hello Support Team,</p>
                               
                               <p>A client has submitted a request via the <strong>OneInvoice</strong> contact form.</p>
                               
                               <p>
                               🔹 <strong>Name:</strong> {firstName} {lastName}<br/>
                               🔹 <strong>Email:</strong> {email}<br/>
                               🔹 <strong>Message / Remarks:</strong><br/>
                               <span style='margin-left: 20px; padding: 10px; background-color: #f9f9f9; display: block; border-left: 4px solid #2c3e50;'>{message}</span>
                               </p>
                               
                               <p>Please review and respond accordingly.</p>
                               
                               <p>Regards,<br/>
                               OneInvoice System</p>
                               ";

            return new EmailTemplateDTO
            {
                EmailBody = emailBody,
                EmailSubject = "New Client Inquiry [Request Type e.g System Help/ Other ]"
            };
        }
    }
}