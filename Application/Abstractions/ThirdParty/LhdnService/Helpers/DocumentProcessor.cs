using Application.Abstractions.ThirdParty.LhdnService.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Application.Abstractions.ThirdParty.LhdnService.Helpers;
public static class DocumentProcessor
{
    //// UBL Invoice Class
    //[XmlRoot("Invoice", Namespace = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2")]
    //public class UblInvoice
    //{
    //    [XmlElement("cbc:ID")]
    //    public string InvoiceID { get; set; }

    //    [XmlElement("cbc:IssueDate")]
    //    public string IssueDate { get; set; }

    //    [XmlElement("cbc:IssueTime")]
    //    public string IssueTime { get; set; }

    //    [XmlElement("cbc:InvoiceTypeCode")]
    //    public string InvoiceTypeCode { get; set; }

    //    [XmlElement("cbc:DocumentCurrencyCode")]
    //    public string DocumentCurrencyCode { get; set; }

    //    [XmlElement("cbc:TaxCurrencyCode")]
    //    public string TaxCurrencyCode { get; set; }

    //    [XmlElement("cac:InvoicePeriod")]
    //    public InvoicePeriod InvoicePeriod { get; set; }

    //    [XmlElement("cac:BillingReference")]
    //    public BillingReference BillingReference { get; set; }

    //    [XmlElement("cac:AccountingSupplierParty")]
    //    public AccountingParty AccountingSupplierParty { get; set; }

    //    [XmlElement("cac:AccountingCustomerParty")]
    //    public AccountingParty AccountingCustomerParty { get; set; }

    //    [XmlElement("cac:TaxTotal")]
    //    public TaxTotal TaxTotal { get; set; }

    //    [XmlElement("cac:LegalMonetaryTotal")]
    //    public LegalMonetaryTotal LegalMonetaryTotal { get; set; }

    //    [XmlElement("cac:InvoiceLine")]
    //    public List<InvoiceLine> InvoiceLines { get; set; }
    //}

    //public class InvoicePeriod
    //{
    //    [XmlElement("cbc:StartDate")]
    //    public string StartDate { get; set; }

    //    [XmlElement("cbc:EndDate")]
    //    public string EndDate { get; set; }

    //    [XmlElement("cbc:Description")]
    //    public string Description { get; set; }
    //}

    //public class BillingReference
    //{
    //    [XmlElement("cbc:ID")]
    //    public string ID { get; set; }

    //    [XmlElement("cbc:DocumentDescription")]
    //    public string DocumentDescription { get; set; }
    //}

    //public class AccountingParty
    //{
    //    [XmlElement("cbc:AdditionalAccountID")]
    //    public string AdditionalAccountID { get; set; }

    //    [XmlElement("cac:Party")]
    //    public Party Party { get; set; }
    //}

    //public class Party
    //{
    //    [XmlElement("cbc:IndustryClassificationCode")]
    //    public string IndustryClassificationCode { get; set; }

    //    [XmlElement("cac:PartyIdentification")]
    //    public List<PartyIdentification> PartyIdentifications { get; set; }

    //    [XmlElement("cac:PostalAddress")]
    //    public PostalAddress PostalAddress { get; set; }

    //    [XmlElement("cac:PartyLegalEntity")]
    //    public PartyLegalEntity PartyLegalEntity { get; set; }

    //    [XmlElement("cac:Contact")]
    //    public Contact Contact { get; set; }
    //}

    //public class PartyIdentification
    //{
    //    [XmlElement("cbc:ID")]
    //    public string ID { get; set; }
    //}

    //public class PostalAddress
    //{
    //    [XmlElement("cbc:CityName")]
    //    public string CityName { get; set; }

    //    [XmlElement("cbc:PostalZone")]
    //    public string PostalZone { get; set; }

    //    [XmlElement("cbc:CountrySubentityCode")]
    //    public string CountrySubentityCode { get; set; }

    //    [XmlElement("cac:AddressLine")]
    //    public string AddressLine { get; set; }

    //    [XmlElement("cac:Country")]
    //    public Country Country { get; set; }
    //}

    //public class Country
    //{
    //    [XmlElement("cbc:IdentificationCode")]
    //    public string IdentificationCode { get; set; }
    //}

    //public class PartyLegalEntity
    //{
    //    [XmlElement("cbc:RegistrationName")]
    //    public string RegistrationName { get; set; }
    //}

    //public class Contact
    //{
    //    [XmlElement("cbc:Telephone")]
    //    public string Telephone { get; set; }

    //    [XmlElement("cbc:ElectronicMail")]
    //    public string ElectronicMail { get; set; }
    //}

    //public class TaxTotal
    //{
    //    [XmlElement("cbc:TaxAmount")]
    //    public string TaxAmount { get; set; }

    //    [XmlElement("cac:TaxSubtotal")]
    //    public TaxSubtotal TaxSubtotal { get; set; }
    //}

    //public class TaxSubtotal
    //{
    //    [XmlElement("cbc:TaxableAmount")]
    //    public string TaxableAmount { get; set; }

    //    [XmlElement("cbc:TaxAmount")]
    //    public string TaxAmount { get; set; }

    //    [XmlElement("cac:TaxCategory")]
    //    public TaxCategory TaxCategory { get; set; }
    //}

    //public class TaxCategory
    //{
    //    [XmlElement("cbc:ID")]
    //    public string ID { get; set; }

    //    [XmlElement("cbc:Percent")]
    //    public string Percent { get; set; }

    //    [XmlElement("cac:TaxScheme")]
    //    public TaxScheme TaxScheme { get; set; }
    //}

    //public class TaxScheme
    //{
    //    [XmlElement("cbc:ID")]
    //    public string ID { get; set; }
    //}

    //public class LegalMonetaryTotal
    //{
    //    [XmlElement("cbc:LineExtensionAmount")]
    //    public string LineExtensionAmount { get; set; }

    //    [XmlElement("cbc:TaxExclusiveAmount")]
    //    public string TaxExclusiveAmount { get; set; }

    //    [XmlElement("cbc:TaxInclusiveAmount")]
    //    public string TaxInclusiveAmount { get; set; }

    //    [XmlElement("cbc:ChargeTotalAmount")]
    //    public string ChargeTotalAmount { get; set; }

    //    [XmlElement("cbc:PayableRoundingAmount")]
    //    public string PayableRoundingAmount { get; set; }

    //    [XmlElement("cbc:PayableAmount")]
    //    public string PayableAmount { get; set; }
    //}

    //public class InvoiceLine
    //{
    //    [XmlElement("cbc:ID")]
    //    public string ID { get; set; }

    //    [XmlElement("cbc:InvoicedQuantity")]
    //    public string InvoicedQuantity { get; set; }

    //    [XmlElement("cbc:LineExtensionAmount")]
    //    public string LineExtensionAmount { get; set; }

    //    [XmlElement("cac:TaxTotal")]
    //    public TaxTotal TaxTotal { get; set; }

    //    [XmlElement("cac:Item")]
    //    public Item Item { get; set; }

    //    [XmlElement("cac:Price")]
    //    public Price Price { get; set; }
    //}

    //public class Item
    //{
    //    [XmlElement("cbc:Description")]
    //    public string Description { get; set; }

    //    [XmlElement("cac:OriginCountry")]
    //    public Country OriginCountry { get; set; }
    //}

    //public class Price
    //{
    //    [XmlElement("cbc:PriceAmount")]
    //    public string PriceAmount { get; set; }
    //}

    /// <summary>
    /// Converts a document to Base64 format and computes its SHA256 hash.
    /// </summary>
    /// <param name="document">The document content (JSON or XML).</param>
    /// <param name="format">The format of the document ("JSON" or "XML").</param>
    /// <returns>A processed DocumentRequest object.</returns>
    public static List<DocumentSubmissionRequest> ProcessDocument(object document, string format, string codeNumber)
    {
        if (document is IEnumerable<object> documentList)  // Check if it's a list of documents
        {
            return documentList.Select(doc => ProcessSingleDocument(doc, format, codeNumber)).ToList();
        }
        else
        {
            return new List<DocumentSubmissionRequest> { ProcessSingleDocument(document, format, codeNumber) };
        }
    }
    private static DocumentSubmissionRequest ProcessSingleDocument(object document, string format, string codeNumber)
    {
        string serializedDocument = format.ToUpper() switch
        {
            "JSON" => SerializeToJson(document),
            "XML" => SerializeToXml(document),
            _ => throw new ArgumentException("Unsupported format. Use 'JSON' or 'XML'.")
        };

        string base64Document = ConvertToBase64(serializedDocument);
        string documentHash = ComputeSha256Hash(serializedDocument);

        return new DocumentSubmissionRequest
        {
            Format = format,
            DocumentBase64 = base64Document,
            DocumentHash = documentHash,
            CodeNumber = codeNumber
        };
    }

    private static string SerializeToJson(object document)
    {
        return JsonSerializer.Serialize(document, new JsonSerializerOptions { WriteIndented = false });
    }

    private static string SerializeToXml(object document)
    {
        try
        {
            // Check if the document is of type UblInvoice
            if (document is InvoiceXmlDto ublInvoice)
            {
                return SerializeUblInvoice(ublInvoice);
            }

            // Fallback for other types of objects
            var xmlSerializerFallback = new XmlSerializer(document.GetType());
            using var stringWriterFallback = new StringWriter();
            xmlSerializerFallback.Serialize(stringWriterFallback, document);
            return stringWriterFallback.ToString();
        }
        catch (InvalidOperationException ex)
        {
            throw new Exception("Failed to serialize object to XML. Ensure the object has a parameterless constructor and public properties.", ex);
        }
    }

    public static string SerializeUblInvoice(InvoiceXmlDto invoice)
    {
        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add("cbc", "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2");
        namespaces.Add("cac", "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2");

        var xmlSerializer = new XmlSerializer(typeof(InvoiceXmlDto));

        using (var stringWriter = new System.IO.StringWriter())
        using (var xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings { Indent = true }))
        {
            xmlSerializer.Serialize(xmlWriter, invoice, namespaces);
            string xmlString = stringWriter.ToString();

            // Perform a string replacement to convert _x003A_ to colon
            xmlString = xmlString.Replace("_x003A_", ":");

            return xmlString;
        }
    }

    private static string ConvertToBase64(string input)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        return Convert.ToBase64String(bytes);
    }

    private static string ComputeSha256Hash(string input)
    {
        using var sha256 = SHA256.Create();
        byte[] bytes = Encoding.UTF8.GetBytes(input);
        byte[] hashBytes = sha256.ComputeHash(bytes);
        return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
    }
}