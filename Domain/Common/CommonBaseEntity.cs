using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class CommonBaseEntity<T> : CommonEntity
    {
        public T Id { get; set; }
        protected CommonBaseEntity()
        {
            if (typeof(T) == typeof(Guid))
            {
                Id = (T)(object)Guid.NewGuid(); // Auto-generate GUID
            }
        }
    }
}
