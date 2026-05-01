using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class InvoiceLog : BaseEntity<int>
    {
        public int? InvoiceId { get; private set; } 
        public string? UuId { get; private set; }
        public string MethodName { get; private set; } = string.Empty;
        public DateTime CreatedDateTime { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public string?  InnerException { get; private set; }
        public string? StackTrace { get; private set; }
        public string? ExceptionDetail { get; private set; }
        public string  LogLevel { get; private set; } = string.Empty;
        public Invoice Invoice { get; set; }
        public InvoiceLog()
        {
            
        }
        public InvoiceLog(int? inviceId , string? uuid , string methodName, DateTime createdDateTime, string message,string? innerException , string? stackTrace,string logLevel,string? exceptionDetail)
        {
            InvoiceId = inviceId;
            UuId = uuid;
            MethodName = methodName;
            CreatedDateTime = createdDateTime;
            Message = message;
            InnerException = innerException;
            StackTrace = stackTrace;
            LogLevel = logLevel;
            ExceptionDetail = exceptionDetail;
}


    }
}
