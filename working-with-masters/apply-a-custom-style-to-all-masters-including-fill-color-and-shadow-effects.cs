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

            // Iterate over all masters in the diagram
            foreach (Master master in diagram.Masters)
            {
                // Iterate over each shape within the master
                foreach (Shape shape in master.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Apply solid fill color (example: red)
                    shape.Fill.FillForegnd.Value = "#FF0000";
                    shape.Fill.FillPattern.Value = 1; // Solid fill

                    // Apply simple shadow effect
                    shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;
                    shape.Fill.ShdwForegnd.Value = "#000000";          // Shadow color (black)
                    shape.Fill.ShdwForegndTrans.Value = 0.3;          // 30% transparency
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}