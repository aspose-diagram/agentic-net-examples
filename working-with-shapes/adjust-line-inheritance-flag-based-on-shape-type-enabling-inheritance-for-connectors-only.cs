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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                // Iterate shapes using the collection count
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];

                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape is a connector (1-D shape)
                    if (shape.OneD)
                    {
                        // Enable line inheritance for connectors
                        // Set the line color to inherit from parent/master
                        shape.Line.LineColor.Ufe.F = "INHERITED()";
                    }
                    else
                    {
                        // Disable line inheritance for non-connectors
                        // Assign the inherited line color value explicitly to the shape's line color
                        shape.Line.LineColor.Value = shape.InheritLine.LineColor.Value;
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}