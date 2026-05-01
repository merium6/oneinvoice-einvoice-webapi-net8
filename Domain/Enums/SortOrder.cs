using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SortOrder
    {
        [EnumMember(Value = "asc")]
        Asc = 1,

        [EnumMember(Value = "desc")]
        Desc = 2
    }

}
