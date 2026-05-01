using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class ValidationStepResult : BaseEntity<int>
{
    public string Name { get; private set; } = string.Empty;
    public string Status { get; private set; } = string.Empty;

    // Foreign key to the InvoiceResponseError entity
    public int? ErrorId { get; private set; }  // Optional, as errors might not exist for every ValidationStepResult

    // Navigation property for the related error
    public InvoiceResponseError? Error { get; private set; }

    //Foreign Key to DocumentDetail
    public int? DocumentDetailId { get; private set; }

    // Navigation property for DocumentValidationResult
    public DocumentDetail DocumentDetail { get; private set; }

    // Constructor to initialize properties
    public ValidationStepResult(string name, string status, int? errorId = null, int? documentDetailId = null)
    {
        Name = name;
        Status = status;
        //DocumentValidationResultId = documentValidationResultId;
        ErrorId = errorId;
        DocumentDetailId = documentDetailId;
        
    }
}

