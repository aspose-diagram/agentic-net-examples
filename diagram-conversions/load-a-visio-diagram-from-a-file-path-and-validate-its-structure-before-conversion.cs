using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path after conversion
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // ----- Validation Phase -----
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("Validation failed: Diagram contains no pages.");
                    return;
                }

                // Iterate through each page to validate its contents
                foreach (Page page in diagram.Pages)
                {
                    // Check that the page has at least one shape
                    if (page.Shapes.Count == 0)
                    {
                        Console.WriteLine($"Warning: Page \"{page.NameU}\" has no shapes.");
                        continue;
                    }

                    // Validate each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Verify the shape is not marked as deleted
                        if (shape.Del == BOOL.True)
                        {
                            Console.WriteLine($"Info: Shape ID {shape.ID} on page \"{page.NameU}\" is marked as deleted.");
                        }

                        // If the shape references a master, ensure the master exists
                        if (shape.Master == null)
                        {
                            Console.WriteLine($"Warning: Shape ID {shape.ID} on page \"{page.NameU}\" has no master assigned.");
                        }
                    }
                }

                // ----- Conversion Phase -----
                // Save the validated diagram as PDF
                diagram.Save(outputPath, SaveFileFormat.Pdf);
                Console.WriteLine($"Diagram successfully converted and saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading, validation, or saving
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}