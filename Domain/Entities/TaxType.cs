using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class TaxType : BaseEntity<int>
    {
        public string Code { get; private set; }
        public string Description { get; private set; }
        public decimal? Rate { get; private set; }
        private TaxType() { }
        public TaxType(string name, string description, decimal? rate)
        {
            Code = name;
            Description = description;
            Rate = rate;
        }
        public void Update(string name, string description, decimal? rate)
        {
            Code = name;
            Description = description;
            Rate = rate;
        }
    }
}
