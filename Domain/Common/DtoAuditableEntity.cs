using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class DtoAuditableEntity
    {
       
        public DateTime CreatedAt { get; set; } 
       
        public string CreatedBy { get; set; } 
     
        public bool IsActive { get; set; } 

    }
}
