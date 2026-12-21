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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page of the diagram
                Page page = diagram.Pages[0];

                // Add a rectangle shape to the page
                // Coordinates are in inches; using (1,1) as an example
                long shapeId = page.AddShape(1.0, 1.0, "Rectangle");
                Shape shape = page.Shapes.GetShape(shapeId);

                // Create a new hyperlink that uses a mailto: address
                Hyperlink link = new Hyperlink();
                link.Name = "EmailLink";
                link.Address.Value = "mailto:someone@example.com";
                // Open in the same window
                link.NewWindow.Value = BOOL.False;

                // Add the hyperlink to the shape's collection
                shape.Hyperlinks.Add(link);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}