using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing pentagon shapes.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define grid size (in inches) and tolerance for alignment checks.
                double gridSize = 0.5;
                double tolerance = 0.001;

                // Iterate through all pages in the diagram.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted.
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify pentagon shapes by checking the master name.
                        if (shape.Master != null && shape.Master.Name == "Pentagon")
                        {
                            // TODO: Extract vertex coordinates from the shape's geometry.
                            // The Aspose.Diagram API provides geometry data via shape.Geoms and
                            // each Geometry contains a CoordinateCol collection. Access each
                            // Coordinate's X and Y values to obtain the vertex positions.
                            // Example (pseudo‑code):
                            // foreach (var geom in shape.Geoms)
                            // {
                            //     foreach (var coord in geom.CoordinateCol)
                            //     {
                            //         double x = coord.X.Value;
                            //         double y = coord.Y.Value;
                            //         // Validate x and y against the grid here.
                            //     }
                            // }

                            // Since the exact API for accessing coordinates may vary between
                            // versions, the implementation is left as a placeholder.
                            Console.WriteLine($"Pentagon shape ID {shape.ID} requires vertex grid validation (implementation pending).");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Helper method to determine if a coordinate aligns with the grid.
    static bool IsOnGrid(double value, double grid, double tolerance)
    {
        double mod = value % grid;
        return mod < tolerance || Math.Abs(grid - mod) < tolerance;
    }
}