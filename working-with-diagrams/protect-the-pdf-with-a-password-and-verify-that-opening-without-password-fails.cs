using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths and password.
        string inputPath = "input.vsdx";
        string outputPdfPath = "output.pdf";
        string password = "password";

        // Guard: ensure the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the Visio diagram and save it as a password‑protected PDF.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PDF save options with encryption details.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.EncryptionDetails = new PdfEncryptionDetails(
                    password,
                    "owner",
                    PdfEncryptionAlgorithm.RC4_128);

                // Save the diagram to PDF using the specified options.
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF creation: {ex.Message}");
            return;
        }

        // Verify that opening the PDF without a password fails.
        try
        {
            // Attempt to load the PDF without providing a password.
            var pdfDoc = new Aspose.Pdf.Document(outputPdfPath);
            // If no exception is thrown, protection did not work.
            Console.Error.WriteLine("Error: PDF opened without password; protection failed.");
        }
        catch (Exception)
        {
            // Expected failure indicates that the PDF is protected.
            Console.WriteLine("PDF protection verified: cannot open without password.");
        }

        // Verify that opening the PDF with the correct password succeeds.
        try
        {
            // Load the PDF using the password.
            var pdfDoc = new Aspose.Pdf.Document(outputPdfPath, password);
            Console.WriteLine("PDF opened with password successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to open PDF with password: {ex.Message}");
        }
    }
}