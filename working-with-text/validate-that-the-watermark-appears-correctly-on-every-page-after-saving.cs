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
        // Output Visio file after adding watermark
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Add watermark to every page and save the diagram
        try
        {
            // Load the source diagram inside a using block (mandatory disposal pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Watermark properties
                string watermarkText = "Watermark";
                string fontName = "Calibri";
                string fontColor = "#a5a5a5";
                double fontSize = 0.25; // size in inches

                // Iterate through all pages and add a full‑page text shape as watermark
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Add the watermark text shape covering the whole page
                    // AddText returns a Shape object; we do not need to keep a reference here
                    page.AddText(0, 0, pageWidth, pageHeight, watermarkText, fontName, fontColor, fontSize);
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during watermark addition or saving: {ex.Message}");
            return;
        }

        // Validate that the watermark appears on every page of the saved diagram
        try
        {
            using (Diagram savedDiagram = new Diagram(outputPath))
            {
                bool allPagesValid = true;

                foreach (Page page in savedDiagram.Pages)
                {
                    bool watermarkFound = false;

                    // Scan all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Ensure the shape has text and compare the plain text value
                        if (shape.Text != null && shape.Text.Value != null &&
                            shape.Text.Value.Text == "Watermark")
                        {
                            watermarkFound = true;
                            break;
                        }
                    }

                    if (!watermarkFound)
                    {
                        Console.Error.WriteLine($"Watermark not found on page ID {page.ID}.");
                        allPagesValid = false;
                    }
                }

                if (allPagesValid)
                {
                    Console.WriteLine("Watermark validation succeeded: present on all pages.");
                }
                else
                {
                    throw new Exception("Watermark validation failed on one or more pages.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during watermark validation: {ex.Message}");
        }
    }
}