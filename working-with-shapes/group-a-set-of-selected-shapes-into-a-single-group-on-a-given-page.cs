using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Page name to operate on
        string pageName = "Page-1";
        // IDs of shapes to be grouped
        long shapeId1 = 7;
        long shapeId2 = 494;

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

            // Retrieve the target page by name
            Page page = diagram.Pages.GetPage(pageName);
            if (page == null)
            {
                Console.Error.WriteLine($"Page not found: {pageName}");
                return;
            }

            // Retrieve the shapes to be grouped
            Shape shape1 = page.Shapes.GetShape(shapeId1);
            Shape shape2 = page.Shapes.GetShape(shapeId2);
            if (shape1 == null || shape2 == null)
            {
                Console.Error.WriteLine("One or more shape IDs were not found on the page.");
                return;
            }

            // Group the selected shapes
            Shape[] shapesToGroup = new Shape[] { shape1, shape2 };
            Shape groupShape = page.Shapes.Group(shapesToGroup);
            // Optionally, you can work with the returned groupShape here

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}