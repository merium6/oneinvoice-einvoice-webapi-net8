using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class PaymentMode : BaseEntity<int>
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public PaymentMode(string name, string description)
        {
            Name = name;
            Description = description;
        }
        public void Update(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}
