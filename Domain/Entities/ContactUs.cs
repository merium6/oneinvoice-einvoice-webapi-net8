using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ContactUs : CommonBaseEntity<int>
    {
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string? PhoneNumber { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string Message { get; private set; } = string.Empty;

        public ContactUs()
        {
            
        }
        public ContactUs(string firstName,string lastName,string? phoneNumber,string email,string message)
        {
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Email = email;
            Message = message;
        }

    }
}
