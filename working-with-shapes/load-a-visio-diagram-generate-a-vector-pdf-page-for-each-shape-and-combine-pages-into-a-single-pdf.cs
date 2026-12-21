using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output combined PDF file
        string outputPath = "output.pdf";
        // Temporary folder to store per‑shape PDFs
        string tempFolder = "tempShapePdfs";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the temporary folder exists
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);
            // Iterate through each page and each shape on the page
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Build a unique file name for the shape PDF
                    string shapePdfPath = Path.Combine(tempFolder, $"shape_{shape.ID}.pdf");
                    try
                    {
                        // Export the current shape to a vector PDF page
                        // The Shape.ToPdf method creates a PDF file containing the shape as a vector graphic
                        shape.ToPdf(shapePdfPath);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to export shape ID {shape.ID} to PDF: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram or processing shapes: {ex.Message}");
            return;
        }

        try
        {
            // Create a new Aspose.Pdf document to hold the combined pages
            var combinedPdf = new Aspose.Pdf.Document();

            // Get all generated shape PDF files
            string[] shapePdfFiles = Directory.GetFiles(tempFolder, "*.pdf");
            foreach (string shapePdfFile in shapePdfFiles)
            {
                try
                {
                    // Load the individual shape PDF
                    var partPdf = new Aspose.Pdf.Document(shapePdfFile);
                    // Append each page from the part PDF to the combined document
                    foreach (Aspose.Pdf.Page page in partPdf.Pages)
                    {
                        combinedPdf.Pages.Add(page);
                    }
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Failed to merge PDF file {shapePdfFile}: {ex.Message}");
                }
            }

            // Save the combined PDF to the final output path
            combinedPdf.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error combining PDFs: {ex.Message}");
            return;
        }
        finally
        {
            // Clean up temporary files
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
            catch
            {
                // Suppress any cleanup errors
            }
        }

        Console.WriteLine($"Combined PDF created successfully at: {outputPath}");
    }
}