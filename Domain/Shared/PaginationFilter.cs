using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain.Shared;

public class PaginationFilter
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; } // For filtering by keyword

    // Sorting - Only allows one column at a time
    private string? _sortColumn;
    public string? SortColumn
    {
        get => _sortColumn;
        set => _sortColumn = !string.IsNullOrWhiteSpace(value) ? value.Trim().ToLower() : null;
    }

    // ✅ Force Swagger to use string representation
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SortOrder SortOrder { get; set; } = SortOrder.Asc;
    // ✅ NEW: Option to return all results (ignores pagination if true)
    public bool GetAllResults { get; set; } = false;
}

