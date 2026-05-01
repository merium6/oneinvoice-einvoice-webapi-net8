using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class CurrencyCode : BaseEntity<int>
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        public string Symbol { get; private set; }
        public CurrencyCode(string code, string name, string symbol)
        {
            Code = code;
            Name = name;
            Symbol = symbol;
        }
        public void Update(string code, string name, string symbol)
        {
            Code = code;
            Name = name;
            Symbol = symbol;
        }
    }
}
