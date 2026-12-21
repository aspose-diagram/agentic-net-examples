using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the page
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];

                        // Process only connector shapes (1-D shapes)
                        if (shape.OneD)
                        {
                            // Ensure the shape has at least one geometry section
                            if (shape.Geoms.Count == 0)
                            {
                                // Add a new geometry if none exists
                                shape.Geoms.Add(new Geom());
                            }

                            // Work with the first geometry section
                            Geom geom = (Geom)shape.Geoms[0];

                            // Mark all existing coordinate rows for deletion
                            for (int j = 0; j < geom.CoordinateCol.Count; j++)
                            {
                                // Each row can be a MoveTo, LineTo, etc.; set its Del flag
                                // The Del property is of type BOOL
                                // Use direct cast to dynamic to access Del safely
                                var row = geom.CoordinateCol[j];
                                // All geometry row types inherit from a base that has Del
                                // Set deletion flag
                                // Using reflection-like approach is avoided; instead, check known types
                                if (row is MoveTo moveTo)
                                {
                                    moveTo.Del = BOOL.True;
                                }
                                else if (row is LineTo lineTo)
                                {
                                    lineTo.Del = BOOL.True;
                                }
                                else if (row is ArcTo arcTo)
                                {
                                    arcTo.Del = BOOL.True;
                                }
                                else if (row is EllipticalArcTo ellArcTo)
                                {
                                    ellArcTo.Del = BOOL.True;
                                }
                                // Add other geometry types as needed
                            }

                            // Clear existing coordinates
                            geom.CoordinateCol.Clear();

                            // Add a new MoveTo segment at (0,0)
                            MoveTo start = new MoveTo();
                            start.X.Value = 0.0;
                            start.Y.Value = 0.0;
                            geom.CoordinateCol.Add(start);

                            // Add a new LineTo segment to (1,0) as a simple straight segment
                            LineTo line = new LineTo();
                            line.X.Value = 1.0;
                            line.Y.Value = 0.0;
                            geom.CoordinateCol.Add(line);

                            // Optionally set routing style to right-angle for clarity
                            shape.Layout.ShapeRouteStyle.Value = ShapeRouteStyleValue.RightAngle;

                            // Enable free rerouting to allow automatic adjustments
                            shape.Layout.ConFixedCode.Value = ConFixedCodeValue.RerouteFreely;

                            // Optionally adjust line weight for better visibility
                            shape.Line.LineWeight.Value = 0.02;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}