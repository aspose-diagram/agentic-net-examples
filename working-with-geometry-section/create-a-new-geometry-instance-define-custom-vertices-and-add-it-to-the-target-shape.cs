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

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Get the first page
                Page page = diagram.Pages[0];

                // Find the first non-deleted shape on the page
                Shape targetShape = null;
                foreach (Shape s in page.Shapes)
                {
                    if (s.Del == BOOL.False)
                    {
                        targetShape = s;
                        break;
                    }
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No non-deleted shape found on the first page.");
                    return;
                }

                // Create a new geometry (Geom) instance
                Geom newGeom = new Geom();

                // Define custom vertices for a simple rectangle
                // MoveTo (0,0)
                MoveTo move = new MoveTo();
                move.X.Value = 0.0;
                move.Y.Value = 0.0;
                newGeom.CoordinateCol.Add(move);

                // LineTo (2,0)
                LineTo line1 = new LineTo();
                line1.X.Value = 2.0;
                line1.Y.Value = 0.0;
                newGeom.CoordinateCol.Add(line1);

                // LineTo (2,2)
                LineTo line2 = new LineTo();
                line2.X.Value = 2.0;
                line2.Y.Value = 2.0;
                newGeom.CoordinateCol.Add(line2);

                // LineTo (0,2)
                LineTo line3 = new LineTo();
                line3.X.Value = 0.0;
                line3.Y.Value = 2.0;
                newGeom.CoordinateCol.Add(line3);

                // LineTo (0,0) to close the shape
                LineTo line4 = new LineTo();
                line4.X.Value = 0.0;
                line4.Y.Value = 0.0;
                newGeom.CoordinateCol.Add(line4);

                // Add the new geometry to the target shape
                targetShape.Geoms.Add(newGeom);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}