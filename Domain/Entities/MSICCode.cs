using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class MSICCode : BaseEntity<int> // Primary Key: int
{
    public int CategoryId { get; private set; } // Foreign Key to MSICCategory
    public string Code { get; private set; } // e.g., "01111"
    public string Description { get; private set; } // e.g., "Growing of maize"

    public MSICCategory Category { get; set; } // Navigation Property
    public ICollection<Company> Companies { get; set; } = new List<Company>(); // One-to-Many with Company

    // ✅ Private parameterless constructor for EF Core
    private MSICCode() { }

    // ✅ Public constructor for creating a new MSICCode
    public MSICCode(int categoryId, string code, string description)
    {
        CategoryId = categoryId;
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }

    // ✅ Public method to update MSICCode details
    public void UpdateDetails(int categoryId, string code, string description)
    {
        CategoryId = categoryId;
        Code = !string.IsNullOrWhiteSpace(code) ? code : Code;
        Description = !string.IsNullOrWhiteSpace(description) ? description : Description;
    }
}
