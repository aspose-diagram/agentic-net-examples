using System;
using System.IO;
using System.Collections.Generic;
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
        // Temporary folder for per‑shape PDFs
        string tempFolder = "tempShapePdfs";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure temporary folder exists
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Process only the first page (adjust if needed)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // List to keep paths of generated PDFs
            List<string> shapePdfPaths = new List<string>();

            // Iterate layers in their original order
            foreach (Layer layer in page.PageSheet.Layers)
            {
                // Iterate all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Get the layer membership string (semicolon‑separated indices)
                    string membership = shape.LayerMem?.LayerMember?.Value ?? string.Empty;
                    if (string.IsNullOrEmpty(membership))
                        continue;

                    // Split and check if the current layer index is present
                    string[] indices = membership.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string idxStr in indices)
                    {
                        if (int.TryParse(idxStr.Trim(), out int idx) && idx == layer.IX)
                        {
                            // Export the shape to an individual PDF file
                            string shapePdfPath = Path.Combine(tempFolder, $"shape_{shape.ID}.pdf");
                            shape.ToPdf(shapePdfPath);
                            shapePdfPaths.Add(shapePdfPath);
                            break; // Shape processed for this layer, move to next shape
                        }
                    }
                }
            }

            // Merge individual PDFs into a single document using Aspose.Pdf (fully qualified)
            Aspose.Pdf.Document finalPdf = new Aspose.Pdf.Document();

            foreach (string pdfPath in shapePdfPaths)
            {
                // Load the temporary PDF
                Aspose.Pdf.Document part = new Aspose.Pdf.Document(pdfPath);
                // Append each page from the part to the final document
                foreach (Aspose.Pdf.Page pageToAdd in part.Pages)
                {
                    finalPdf.Pages.Add(pageToAdd);
                }
            }

            // Save the combined PDF
            finalPdf.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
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
    }
}