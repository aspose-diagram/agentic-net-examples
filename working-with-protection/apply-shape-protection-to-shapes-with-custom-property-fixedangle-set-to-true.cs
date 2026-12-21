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
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check each custom property of the shape
                    foreach (Prop prop in shape.Props)
                    {
                        // Look for the "FixedAngle" property
                        if (prop.Name == "FixedAngle")
                        {
                            // If the property value is true (case-insensitive), apply protection
                            if (string.Equals(prop.Value.Val, "True", StringComparison.OrdinalIgnoreCase))
                            {
                                // Lock rotation to prevent angle changes
                                shape.Protection.LockRotate.Value = BOOL.True;
                            }
                            // No need to check other properties once found
                            break;
                        }
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}