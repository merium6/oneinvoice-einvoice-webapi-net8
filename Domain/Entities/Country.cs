using Domain.Common;
using Microsoft.EntityFrameworkCore.Update.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Country : BaseEntity<int>
    {
        public string Name { get; private set; }
        public string Code { get; private set; }
        public string DialingCode { get; private set; }

        public Country(string name, string code, string dialingCode)
        {
            Name = name;
            Code = code;
            DialingCode = dialingCode;
        }
        public void Update(string name, string code, string dialingCode)
        {
            Name = name;
            Code = code;
            DialingCode = dialingCode;
        }
    }
}
