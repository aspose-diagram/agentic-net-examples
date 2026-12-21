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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define geometry indices to process (some may be out of range)
            int[] geometryIndices = new int[] { 0, 1, 5 };

            // Iterate through all pages
            for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
            {
                Page page = diagram.Pages[pageIndex];

                // Iterate through all shapes on the current page
                for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                {
                    Shape shape = page.Shapes[shapeIndex];

                    // Process each requested geometry index for the current shape
                    foreach (int geomIdx in geometryIndices)
                    {
                        try
                        {
                            // Attempt to retrieve the geometry at the specified index
                            Geom geom = (Geom)shape.Geoms[geomIdx];

                            // Example operation: mark the first segment for deletion if it exists
                            if (geom.CoordinateCol.Count > 0)
                            {
                                // Retrieve the first segment (could be MoveTo, LineTo, etc.)
                                var segment = geom.CoordinateCol[0];
                                // Set the deletion flag
                                segment.Del = BOOL.True;
                            }
                        }
                        catch (Exception ex)
                        {
                            // Log detailed error information and continue with the next index
                            Console.Error.WriteLine($"Error processing geometry index {geomIdx} for shape ID {shape.ID} on page {pageIndex}: {ex.Message}");
                            // Skip to the next geometry index
                            continue;
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors that occur during loading or saving
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}