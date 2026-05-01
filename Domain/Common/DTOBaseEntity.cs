using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
   
    public abstract class DTOBaseEntity<T> : DtoAuditableEntity
    {
        public T Id { get; set; }
        protected DTOBaseEntity()
        {
            if (typeof(T) == typeof(Guid))
            {
                Id = (T)(object)Guid.NewGuid(); // Auto-generate GUID
            }
        }
    }

}
