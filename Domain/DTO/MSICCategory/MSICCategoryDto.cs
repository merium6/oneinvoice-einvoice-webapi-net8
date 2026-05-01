using Domain.Common;
using Domain.DTO.MSCICode;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.MSICCategory
{
    public class MSICCategoryDto : DTOBaseEntity<int>
    {
        public string Code { get;  set; }
        public string Description { get;  set; }
        public ICollection<MSCICodeDto> MSICCodes { get; set; } = new List<MSCICodeDto>();
    }
}
