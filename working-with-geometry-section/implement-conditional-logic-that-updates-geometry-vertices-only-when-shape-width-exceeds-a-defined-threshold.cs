using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Width threshold (in inches) for applying geometry updates
        double widthThreshold = 2.0;

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are logically deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape's width exceeds the defined threshold
                        if (shape.XForm.Width.Value > widthThreshold)
                        {
                            // Process each geometry section of the shape
                            foreach (Geom geom in shape.Geoms)
                            {
                                // Iterate over each coordinate (vertex) in the geometry
                                foreach (Coordinate coord in geom.CoordinateCol)
                                {
                                    // Update MoveTo vertices
                                    if (coord is MoveTo moveTo)
                                    {
                                        moveTo.X.Value *= 1.1;
                                        moveTo.Y.Value *= 1.1;
                                    }
                                    // Update LineTo vertices
                                    else if (coord is LineTo lineTo)
                                    {
                                        lineTo.X.Value *= 1.1;
                                        lineTo.Y.Value *= 1.1;
                                    }
                                    // Other coordinate types (e.g., ArcTo) are ignored for this example
                                }
                            }

                            // Refresh shape data after geometry modifications
                            shape.RefreshData();
                        }
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}