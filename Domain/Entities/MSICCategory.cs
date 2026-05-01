using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class MSICCategory : BaseEntity<int> // Primary Key: int
{
    public string Code { get; private set; } // e.g., "A"
    public string Description { get; private set; } // e.g., "AGRICULTURE, FORESTRY AND FISHING"

    public ICollection<MSICCode> MSICCodes { get; set; } = new List<MSICCode>(); // One-to-Many Relationship

    // ✅ Private parameterless constructor for EF Core
    private MSICCategory() { }

    // ✅ Public constructor for creating a new MSICCategory
    public MSICCategory(string code, string description)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }

    // ✅ Public method to update MSICCategory details
    public void UpdateDetails(string code, string description)
    {
        Code = !string.IsNullOrWhiteSpace(code) ? code : Code;
        Description = !string.IsNullOrWhiteSpace(description) ? description : Description;
    }
}
