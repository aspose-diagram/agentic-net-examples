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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Add a rectangle shape to the page
            long shapeId = page.AddShape(1.0, 1.0, "Rectangle");
            Shape shape = page.Shapes.GetShape(shapeId);

            // Record initial hyperlink count
            int initialCount = shape.Hyperlinks != null ? shape.Hyperlinks.Count : 0;

            // Create a new hyperlink
            Hyperlink link = new Hyperlink();
            link.Name = "TestLink";
            link.Address.Value = "https://example.com";
            // Open in the same window
            link.NewWindow.Value = BOOL.False;

            // Add the hyperlink to the shape
            shape.Hyperlinks.Add(link);

            // Verify the hyperlink collection count increased by one
            int newCount = shape.Hyperlinks.Count;
            if (newCount != initialCount + 1)
            {
                throw new Exception($"Hyperlink count mismatch. Expected {initialCount + 1}, but got {newCount}.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);

            Console.WriteLine("Hyperlink added successfully. Test passed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}