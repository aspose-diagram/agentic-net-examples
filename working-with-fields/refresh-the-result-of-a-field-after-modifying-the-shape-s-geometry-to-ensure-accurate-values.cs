using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one shape on the active page
                if (diagram.ActivePage == null || diagram.ActivePage.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("No shapes found on the active page.");
                    return;
                }

                // Retrieve the first shape directly (no need for a separate shape ID)
                Shape shape = diagram.ActivePage.Shapes[0]; // Changed: get Shape instead of ID

                // Verify the shape has geometry sections
                if (shape.Geoms == null || shape.Geoms.Count == 0)
                {
                    Console.Error.WriteLine("Shape does not contain any geometry sections.");
                    return;
                }

                // Access the first geometry section
                Geom geom = (Geom)shape.Geoms[0];
                if (geom.CoordinateCol == null || geom.CoordinateCol.Count == 0)
                {
                    Console.Error.WriteLine("Geometry section does not contain any coordinates.");
                    return;
                }

                // Modify the first coordinate (handle MoveTo or LineTo)
                object firstCoord = geom.CoordinateCol[0];
                if (firstCoord is MoveTo moveTo)
                {
                    moveTo.X.Value += 0.5;
                }
                else if (firstCoord is LineTo lineTo)
                {
                    lineTo.X.Value += 0.5;
                }
                else
                {
                    Console.Error.WriteLine("First coordinate is not a MoveTo or LineTo; cannot modify.");
                }

                // Refresh shape data so any dependent fields recalculate
                shape.RefreshData();

                // Output the value of the first field after refresh, if any
                if (shape.Fields != null && shape.Fields.Count > 0)
                {
                    Field firstField = shape.Fields[0];
                    Console.WriteLine($"Field index {firstField.IX} new value: {firstField.Value.Val}");
                }
                else
                {
                    Console.WriteLine("Shape does not contain any fields.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
