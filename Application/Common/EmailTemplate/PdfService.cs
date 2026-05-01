using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Common.EmailTemplate
{
    public  class PdfService
    {
        public static byte[] GeneratePdf2(string htmlContent, Dictionary<string, string> placeholderValues)
        {
            // Replace placeholders in HTML content
            foreach (var keyValue in placeholderValues)
            {
                htmlContent = htmlContent.Replace($"{{{{{keyValue.Key}}}}}", keyValue.Value);
            }
            string wkhtmltopdfPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"src", "Application", "Common",  "bin", "wkhtmltopdf.exe");

            //// Set the path to the wkhtmltopdf executable
            //string wkhtmltopdfPath = @"C:\Program Files\wkhtmltopdf\bin\wkhtmltopdf.exe";

            // Generate a unique filename for the temporary HTML file
            string tempHtmlFileName = Path.GetTempFileName() + ".html";

            // Save the modified HTML content to a temporary file
            File.WriteAllText(tempHtmlFileName, htmlContent);

            // Generate a unique filename for the output PDF file
            string outputPdfFileName = Path.GetTempFileName() + ".pdf";

            // Run the wkhtmltopdf process
            ProcessStartInfo psi = new ProcessStartInfo(wkhtmltopdfPath)
            {
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Arguments = $"{tempHtmlFileName} {outputPdfFileName}"
            };

            using (Process process = new Process() { StartInfo = psi })
            {
                process.Start();
                process.WaitForExit();
            }

            // Read the generated PDF file into a byte array
            byte[] pdfBytes = File.ReadAllBytes(outputPdfFileName);

            // Clean up temporary files
            File.Delete(tempHtmlFileName);
            File.Delete(outputPdfFileName);

            return pdfBytes;
        }
    }
}
