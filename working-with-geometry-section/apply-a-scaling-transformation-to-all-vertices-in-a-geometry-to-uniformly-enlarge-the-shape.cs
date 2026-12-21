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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Scaling factor to enlarge geometry uniformly
        double scaleFactor = 2.0;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Iterate through each geometry of the shape
                        foreach (Geom geom in shape.Geoms)
                        {
                            // Iterate through each coordinate object in the geometry
                            foreach (object obj in geom.CoordinateCol)
                            {
                                // Apply scaling to MoveTo vertices
                                if (obj is MoveTo move)
                                {
                                    move.X.Value *= scaleFactor;
                                    move.Y.Value *= scaleFactor;
                                }
                                // Apply scaling to LineTo vertices
                                else if (obj is LineTo line)
                                {
                                    line.X.Value *= scaleFactor;
                                    line.Y.Value *= scaleFactor;
                                }
                                // Apply scaling to ArcTo vertices (if present)
                                else if (obj is ArcTo arc)
                                {
                                    arc.X.Value *= scaleFactor;
                                    arc.Y.Value *= scaleFactor;
                                }
                                // Apply scaling to EllipticalArcTo vertices (if present)
                                else if (obj is EllipticalArcTo eArc)
                                {
                                    eArc.X.Value *= scaleFactor;
                                    eArc.Y.Value *= scaleFactor;
                                }
                                // Additional coordinate types can be handled similarly if needed
                            }
                        }

                        // Refresh shape data after geometry modification
                        shape.RefreshData();
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}