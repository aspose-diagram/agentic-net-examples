using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page.
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape.
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page.
            Shape shape = page.Shapes[0];

            // Record the original number of geometries.
            int originalGeomCount = shape.Geoms.Count;

            // Add a new empty geometry to the shape.
            Geom newGeom = new Geom();
            shape.Geoms.Add(newGeom);

            // Calculate the expected geometry count after the addition.
            int expectedGeomCount = originalGeomCount + 1;

            // Validate that the geometry count matches the expectation.
            int actualGeomCount = shape.Geoms.Count;
            if (actualGeomCount != expectedGeomCount)
            {
                throw new Exception($"Geometry count validation failed. Expected: {expectedGeomCount}, Actual: {actualGeomCount}");
            }
            else
            {
                Console.WriteLine($"Geometry count validation succeeded. Count: {actualGeomCount}");
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}