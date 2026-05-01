using Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Domain;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using iTextSharp.tool.xml.html;

namespace Infrastructure.Repositories
{
    public class SendEmail : ISendEmail
    {
        public readonly IConfiguration _configuration;

        public SendEmail(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var smtpClient = new SmtpClient(_configuration["SMTP:OutgoingServer"])
                {
                    Port = int.Parse(_configuration["SMTP:SMTPPort"]),
                    Credentials = new NetworkCredential(
                        _configuration["SMTP:Username"],
                        _configuration["SMTP:Password"]
                    ),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_configuration["Smtp:Username"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(to);

                await smtpClient.SendMailAsync(mailMessage);
            }catch(Exception ex)
            {
                throw;
            }
        }
     
        
        public async Task SendEmailWithAttachment(byte[] attachmentBytes, string fileName, string to, string Subject, string body)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(_configuration["SMTP:Username"]);
                mail.To.Add(to);
                mail.Subject = Subject;
                mail.Body = body;

                // Create the attachment from byte array
                Attachment attachment = new Attachment(new MemoryStream(attachmentBytes), fileName, "application/pdf");
                mail.Attachments.Add(attachment);

                var Port = int.Parse(_configuration["SMTP:SMTPPort"]);
                SmtpClient smtp = new SmtpClient(_configuration["SMTP:OutgoingServer"], Port);
                smtp.Credentials = new NetworkCredential(_configuration["SMTP:Username"], _configuration["SMTP:Password"]);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                throw;
            }
        }


    }
}
