using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;

public class DocumentSubmissionRequest
{
    [JsonPropertyName("format")]
    public string Format { get; set; } = "JSON"; // Default format is JSON

    [JsonPropertyName("document")]
    public string DocumentBase64 { get; set; } // Base64-encoded document JSON/XML

    [JsonPropertyName("documentHash")]
    public string DocumentHash { get; set; } // SHA256 hash of the document

    [JsonPropertyName("codeNumber")]
    public string CodeNumber { get; set; } // Invoice reference number
}