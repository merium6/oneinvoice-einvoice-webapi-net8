using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common;
public abstract class BaseEntity<T> : AuditableEntity
{
    public T Id { get; set; }
    protected BaseEntity()
    {
        if (typeof(T) == typeof(Guid))
        {
            Id = (T)(object)Guid.NewGuid(); // Auto-generate GUID
        }
    }
}
