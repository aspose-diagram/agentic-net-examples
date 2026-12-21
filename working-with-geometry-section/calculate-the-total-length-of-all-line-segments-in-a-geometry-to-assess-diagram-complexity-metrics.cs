using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                double totalLength = 0.0;

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Iterate through each geometry (Geom) of the shape
                        for (int gi = 0; gi < shape.Geoms.Count; gi++)
                        {
                            // Explicitly cast the geometry object
                            Geom geom = (Geom)shape.Geoms[gi];

                            // Ensure the geometry has at least one MoveTo point
                            if (geom.CoordinateCol.MoveToCol.Count == 0)
                                continue;

                            // Starting point of the geometry path
                            double prevX = geom.CoordinateCol.MoveToCol[0].X.Value;
                            double prevY = geom.CoordinateCol.MoveToCol[0].Y.Value;

                            // Sum lengths of all straight line segments (LineTo)
                            for (int li = 0; li < geom.CoordinateCol.LineToCol.Count; li++)
                            {
                                LineTo lineTo = geom.CoordinateCol.LineToCol[li];
                                double x = lineTo.X.Value;
                                double y = lineTo.Y.Value;

                                double dx = x - prevX;
                                double dy = y - prevY;
                                totalLength += Math.Sqrt(dx * dx + dy * dy);

                                prevX = x;
                                prevY = y;
                            }
                        }
                    }
                }

                // Output the total length of line segments
                Console.WriteLine($"Total length of line segments: {totalLength}");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}