using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class DocumentTypeResponseById
{
    public int Id { get; set; }
    public string InvoiceTypeCode { get; set; }
    public string Description { get; set; }
    public DateTime ActiveFrom { get; set; }
    public DateTime? ActiveTo { get; set; }
    public List<DocumentTypeVersion> DocumentTypeVersions { get; set; }
    public List<WorkflowParameter> WorkflowParameters { get; set; }
}
public class DocumentTypeVersion
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime ActiveFrom { get; set; }
    public DateTime? ActiveTo { get; set; }
    public string VersionNumber { get; set; }
    public string Status { get; set; }
}

public class WorkflowParameter
{
    public int Id { get; set; }
    public string Parameter { get; set; }
    public int Value { get; set; }
    public DateTime ActiveFrom { get; set; }
    public DateTime? ActiveTo { get; set; }
}