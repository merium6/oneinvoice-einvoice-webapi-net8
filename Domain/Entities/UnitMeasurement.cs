using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UnitMeasurement : BaseEntity<int>
    {
        public string Code { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public UnitMeasurement(string code, string name, string description)
        {
            Code = code;
            Name = name;
            Description = description;
        }
        public void Update(string code, string name, string description)
        {
            Code = code;
            Name = name;
            Description = description;
        }
    }
}
