using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class InvoiceResponseError
{
    public int Id { get; set; }
    public string? PropertyName { get; private set; }
    public string? PropertyPath { get; private set; }
    public string ErrorCode { get; private set; } = string.Empty;
    public string ErrorMessage { get; private set; } = string.Empty;  // "error" field
    public string? ErrorMessageMS { get; private set; }  // "errorMS" field
    public string? Target { get; private set; }
    public int? ParentErrorId { get; private set; }  // Self-referencing foreign key for nested errors
    public InvoiceResponseError? ParentError { get; private set; }  // Navigation property to the parent error
    public virtual List<InvoiceResponseError?> InnerError { get; set; }
    public virtual ICollection<InvoiceResponseError?> Children { get; set; } = new List<InvoiceResponseError>();
    public InvoiceResponseError() { }
    public InvoiceResponseError(string errorCode, string errorMessage, string? errorMessageMS = null, string? propertyName = null, string? propertyPath = null, string? target = null, int? parentErrorId = null)
    {
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
        ErrorMessageMS = errorMessageMS;
        PropertyName = propertyName;
        PropertyPath = propertyPath;
        Target = target;
        ParentErrorId = parentErrorId;
    }
    public void AddChild(InvoiceResponseError child)
    {
        if (Children == null)
        {
            Children = new List<InvoiceResponseError>();
        }
        child.SetParent(this);
        Children.Add(child);
    }
    public void SetParent(InvoiceResponseError parent)
    {
        ParentError = parent;
        ParentErrorId = parent.Id;
    }
}
