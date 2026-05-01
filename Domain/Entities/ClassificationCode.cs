using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ClassificationCode : BaseEntity<int>
    {
        public string Code { get; private set; }
        public string Description { get; private set; }
        public ClassificationCode(string code, string description)
        {
            Code = code;
            Description = description;
        }
        public void Update(string code, string description)
        {
            Code = code;
            Description = description;
        }
    }
}
