using Domain.Common;
using Domain.DTO.Company;
using Domain.DTO.MSICCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.MSCICode
{
    public class MSCICodeDto : DTOBaseEntity<int>
    {
        public int CategoryId { get;  set; } 
        public string Code { get;  set; } 
        public string Description { get;  set; } 

        public MSICCategoryDto Category { get; set; } 
       
    }
}
