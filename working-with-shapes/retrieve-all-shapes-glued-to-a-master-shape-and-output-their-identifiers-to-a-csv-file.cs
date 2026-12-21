using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output CSV file
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Find the first shape that is based on a master (i.e., has a non‑null Master)
            Shape masterShape = null;
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True) continue; // Skip deleted shapes
                    if (shape.Master != null)
                    {
                        masterShape = shape;
                        break;
                    }
                }
                if (masterShape != null) break;
            }

            if (masterShape == null)
            {
                Console.Error.WriteLine("No master‑based shape found in the diagram.");
                return;
            }

            // Retrieve IDs of all shapes glued to the master shape
            long[] gluedShapeIds = masterShape.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);

            // Write the identifiers to a CSV file
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Optional header
                writer.WriteLine("GluedShapeId");
                foreach (long id in gluedShapeIds)
                {
                    writer.WriteLine(id);
                }
            }

            Console.WriteLine($"Successfully wrote {gluedShapeIds.Length} glued shape IDs to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}