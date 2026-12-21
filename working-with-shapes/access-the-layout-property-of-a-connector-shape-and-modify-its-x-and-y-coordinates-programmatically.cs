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

            // Iterate through pages to find a connector shape
            foreach (Page page in diagram.Pages)
            {
                // Find the first shape that is a dynamic connector
                foreach (Shape shape in page.Shapes)
                {
                    // Check if shape is a 1-D connector and its master name indicates a dynamic connector
                    if (shape.OneD && shape.Master != null && shape.Master.Name != null &&
                        shape.Master.Name.Contains("Dynamic connector"))
                    {
                        // NOTE: The Layout class does not expose direct X/Y coordinate properties.
                        // To change the position of a connector, modify its XForm PinX and PinY values.
                        // This achieves the intended effect of moving the connector.

                        // Set new X coordinate (example value)
                        shape.XForm.PinX.Value = 5.0; // new X position in inches

                        // Set new Y coordinate (example value)
                        shape.XForm.PinY.Value = 3.0; // new Y position in inches

                        // Break after modifying the first connector
                        break;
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