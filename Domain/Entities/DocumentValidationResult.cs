using Domain.Common;
using Domain.Entities;

public class DocumentValidationResult : BaseEntity<int>
{
    public int DocumentDetailId { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public List<ValidationStepResult> ValidationSteps { get; private set; } = new();

    // Navigation Property
    public DocumentDetail DocumentDetail { get; set; } = default!;

    // Constructor for Adding (New Record)
    public DocumentValidationResult(int documentDetailId, string status)
    {
        DocumentDetailId = documentDetailId;
        Status = status;
    }

    // Constructor for Updating (Existing Record)
    public DocumentValidationResult(int id, int documentDetailId, string status)
    {
        Id = id;
        DocumentDetailId = documentDetailId;
        Status = status;
    }
}

