using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Application.Abstractions.ThirdParty.LhdnService.Helpers;
public class DigitalSignatureHelper
{
    public static string GenerateDigitalSignature(
        string xmlData,
        X509Certificate2 certificate,
        string signatureId = "DocSig",
        string digestAlgorithm = "http://www.w3.org/2001/04/xmlenc#sha256",
        string signatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256")
    {
        try
        {
            // Load the XML document
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xmlData);

            // Canonicalize the XML (using xml-c14n11 as per UBL standard)
            string canonicalXml = CanonicalizeXml(doc);

            // Compute the document digest
            byte[] documentDigest = ComputeHash(canonicalXml, digestAlgorithm);
            string base64Digest = Convert.ToBase64String(documentDigest);

            // Create the signature
            XmlElement signatureElement = CreateSignatureElement(certificate, signatureId, base64Digest, signatureMethod);

            // Add the signature to the XML document
            doc.DocumentElement.AppendChild(doc.ImportNode(signatureElement, true));

            // Return the signed XML document as a string
            return doc.OuterXml;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Error generating the digital signature", ex);
        }
    }

    private static string CanonicalizeXml(XmlDocument doc)
    {
        // Canonicalization as per xml-c14n11 (could also use third-party library for XML canonicalization)
        // For simplicity, just return the outer XML
        return doc.OuterXml;
    }

    private static byte[] ComputeHash(string input, string algorithm)
    {
        using (var sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
        }
    }

    private static XmlElement CreateSignatureElement(
        X509Certificate2 certificate,
        string signatureId,
        string documentDigestBase64,
        string signatureMethod)
    {
        // Create the Signature Element (ds:Signature)
        XmlDocument doc = new XmlDocument();
        XmlElement signatureElement = doc.CreateElement("ds", "Signature", "http://www.w3.org/2000/09/xmldsig#");
        signatureElement.SetAttribute("Id", signatureId);

        // Create the SignedInfo Element (ds:SignedInfo)
        XmlElement signedInfo = doc.CreateElement("ds", "SignedInfo", "http://www.w3.org/2000/09/xmldsig#");

        // Add CanonicalizationMethod (ds:CanonicalizationMethod)
        XmlElement canonicalizationMethod = doc.CreateElement("ds", "CanonicalizationMethod", "http://www.w3.org/2000/09/xmldsig#");
        canonicalizationMethod.SetAttribute("Algorithm", "http://www.w3.org/TR/xml-c14n11/#");
        signedInfo.AppendChild(canonicalizationMethod);

        // Add SignatureMethod (ds:SignatureMethod)
        XmlElement signatureMethodElement = doc.CreateElement("ds", "SignatureMethod", "http://www.w3.org/2000/09/xmldsig#");
        signatureMethodElement.SetAttribute("Algorithm", signatureMethod);
        signedInfo.AppendChild(signatureMethodElement);

        // Add Reference (ds:Reference)
        XmlElement reference = doc.CreateElement("ds", "Reference", "http://www.w3.org/2000/09/xmldsig#");
        reference.SetAttribute("URI", "");

        // Create Transforms Element
        XmlElement transforms = doc.CreateElement("ds", "Transforms", "http://www.w3.org/2000/09/xmldsig#");
        XmlElement transform = doc.CreateElement("ds", "Transform", "http://www.w3.org/2000/09/xmldsig#");
        transform.SetAttribute("Algorithm", "http://www.w3.org/1999/REC-xpath-19991116");
        XmlElement xpath = doc.CreateElement("ds", "XPath", "http://www.w3.org/2000/09/xmldsig#");
        xpath.InnerText = "not(//ancestor-or-self::ext:UBLExtensions)";
        transform.AppendChild(xpath);
        transforms.AppendChild(transform);
        reference.AppendChild(transforms);

        // Add DigestMethod (ds:DigestMethod)
        XmlElement digestMethod = doc.CreateElement("ds", "DigestMethod", "http://www.w3.org/2000/09/xmldsig#");
        digestMethod.SetAttribute("Algorithm", "http://www.w3.org/2001/04/xmlenc#sha256");
        reference.AppendChild(digestMethod);

        // Add DigestValue (ds:DigestValue)
        XmlElement digestValue = doc.CreateElement("ds", "DigestValue", "http://www.w3.org/2000/09/xmldsig#");
        digestValue.InnerText = documentDigestBase64;
        reference.AppendChild(digestValue);

        signedInfo.AppendChild(reference);
        signatureElement.AppendChild(signedInfo);

        // Create SignatureValue (ds:SignatureValue)
        XmlElement signatureValue = doc.CreateElement("ds", "SignatureValue", "http://www.w3.org/2000/09/xmldsig#");
        signatureValue.InnerText = "Generated Signature Value"; // Replace with actual signature
        signatureElement.AppendChild(signatureValue);

        // Create KeyInfo (ds:KeyInfo)
        XmlElement keyInfo = doc.CreateElement("ds", "KeyInfo", "http://www.w3.org/2000/09/xmldsig#");
        XmlElement x509Data = doc.CreateElement("ds", "X509Data", "http://www.w3.org/2000/09/xmldsig#");
        XmlElement x509Certificate = doc.CreateElement("ds", "X509Certificate", "http://www.w3.org/2000/09/xmldsig#");
        x509Certificate.InnerText = Convert.ToBase64String(certificate.RawData);
        x509Data.AppendChild(x509Certificate);
        keyInfo.AppendChild(x509Data);
        signatureElement.AppendChild(keyInfo);

        return signatureElement;
    }
}