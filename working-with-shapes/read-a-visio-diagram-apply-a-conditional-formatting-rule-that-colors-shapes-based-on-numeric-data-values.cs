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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has custom properties (Props collection)
                        if (shape.Props == null || shape.Props.Count == 0)
                            continue;

                        // Find a custom property named "Value" (case‑insensitive)
                        Prop targetProp = null;
                        foreach (Prop prop in shape.Props)
                        {
                            // Prop.Label is a Str2Value; compare its Value string
                            if (prop.Label != null && prop.Label.Value != null &&
                                prop.Label.Value.Equals("Value", StringComparison.OrdinalIgnoreCase))
                            {
                                targetProp = prop;
                                break;
                            }
                        }

                        // If the property is not found, move to the next shape
                        if (targetProp == null)
                            continue;

                        // Try to parse the property value as a double
                        double numericValue;
                        if (!double.TryParse(targetProp.Value?.Val, out numericValue))
                            continue; // Not a numeric value, skip this shape

                        // Apply conditional fill color based on the numeric value
                        // Example rule: > 100 => Red, otherwise => Green
                        if (numericValue > 100)
                        {
                            // Solid fill pattern
                            shape.Fill.FillPattern.Value = 1;
                            // Red foreground color (hex string)
                            shape.Fill.FillForegnd.Value = "#FF0000";
                        }
                        else
                        {
                            // Solid fill pattern
                            shape.Fill.FillPattern.Value = 1;
                            // Green foreground color (hex string)
                            shape.Fill.FillForegnd.Value = "#00FF00";
                        }
                    }
                }

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}