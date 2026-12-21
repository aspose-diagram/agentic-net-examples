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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // TODO: Apply custom colors to the shape.
                    // Example (requires correct API):
                    // shape.Fill.FillForegnd.Value = /* custom color value */;
                    // shape.Line.LineColor.Value = /* custom line color value */;

                    // TODO: Validate that the shape's ThemeColor is not null.
                    // Example (requires correct API):
                    // if (shape.ThemeColor == null)
                    // {
                    //     Console.Error.WriteLine($"Shape ID {shape.ID} has a null ThemeColor.");
                    // }
                }
            }

            // Optionally, save the modified diagram (if needed)
            // diagram.Save("output.vsdx", SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}