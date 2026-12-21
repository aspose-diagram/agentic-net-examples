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
            // Load the Visio diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the page
                Shape shape = page.Shapes[0];

                // Ensure the shape has at least one geometry section
                if (shape.Geoms.Count == 0)
                {
                    Console.Error.WriteLine("The shape has no geometry sections.");
                    return;
                }

                // Access the first geometry of the shape (type Geom)
                Geom geom = (Geom)shape.Geoms[0];

                // Ensure the geometry has at least one LineTo command to modify
                if (geom.CoordinateCol.LineToCol.Count == 0)
                {
                    Console.Error.WriteLine("The geometry has no LineTo commands to modify.");
                    return;
                }

                // Modify the first LineTo coordinate (example: shift X and Y by +1.0)
                double deltaX = 1.0;
                double deltaY = 1.0;

                // Update X coordinate
                geom.CoordinateCol.LineToCol[0].X.Value += deltaX;
                // Update Y coordinate
                geom.CoordinateCol.LineToCol[0].Y.Value += deltaY;

                // Save the modified diagram to the output file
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