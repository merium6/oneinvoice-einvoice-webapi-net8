using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace Domain.Interfaces
{
    public interface ISendEmail
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendEmailWithAttachment(byte[] attachmentBytes, string fileName, string to, string Subject, string body);
    }
}
