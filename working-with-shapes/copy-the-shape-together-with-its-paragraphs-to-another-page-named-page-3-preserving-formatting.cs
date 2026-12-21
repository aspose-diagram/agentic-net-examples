using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the target page "Page-3" exists
            Page targetPage = diagram.Pages.GetPage("Page-3");
            if (targetPage == null)
            {
                // Create a new page and set its name
                targetPage = new Page();
                targetPage.Name = "Page-3";
                // Add the new page to the diagram
                diagram.Pages.Add(targetPage);
            }

            // Get the source page (first page in the diagram)
            Page sourcePage = diagram.Pages[0];

            // Find the first shape on the source page
            Shape sourceShape = null;
            foreach (Shape s in sourcePage.Shapes)
            {
                sourceShape = s;
                break;
            }

            if (sourceShape == null)
            {
                Console.Error.WriteLine("No shape found on the source page to copy.");
                return;
            }

            // Create a new shape instance and copy the source shape (including paragraphs and formatting)
            Shape copiedShape = new Shape();
            copiedShape.Copy(sourceShape);

            // Add the copied shape to the target page
            targetPage.Shapes.Add(copiedShape);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}