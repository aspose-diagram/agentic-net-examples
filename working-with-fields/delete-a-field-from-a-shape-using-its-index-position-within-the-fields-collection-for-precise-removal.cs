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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the page and shape indexes (example: first page, first shape)
                int pageIndex = 0;
                int shapeIndex = 0;
                int fieldIndex = 0; // Index of the field to delete within the shape's Fields collection

                // Ensure the page index is valid
                if (pageIndex < 0 || pageIndex >= diagram.Pages.Count)
                {
                    Console.Error.WriteLine("Invalid page index.");
                    return;
                }

                // Retrieve the target page
                Page page = diagram.Pages[pageIndex];

                // Ensure the shape index is valid
                if (shapeIndex < 0 || shapeIndex >= page.Shapes.Count)
                {
                    Console.Error.WriteLine("Invalid shape index.");
                    return;
                }

                // Retrieve the target shape
                Shape shape = page.Shapes[shapeIndex];

                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                {
                    Console.Error.WriteLine("Target shape is marked as deleted.");
                    return;
                }

                // Ensure the field index is within bounds
                if (fieldIndex < 0 || fieldIndex >= shape.Fields.Count)
                {
                    Console.Error.WriteLine("Invalid field index.");
                    return;
                }

                // Get the field to remove
                Field fieldToRemove = shape.Fields[fieldIndex];

                // Remove the field from the shape
                shape.Fields.Remove(fieldToRemove);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}