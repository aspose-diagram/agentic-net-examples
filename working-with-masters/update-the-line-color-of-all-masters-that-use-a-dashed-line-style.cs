using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each master in the diagram
                foreach (Master master in diagram.Masters)
                {
                    bool usesDashedLine = false;

                    // Examine each shape within the master to detect a dashed line pattern
                    foreach (Shape shape in master.Shapes)
                    {
                        // Skip shapes that are logically deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape's line pattern is set to Dash
                        if (shape.Line.LinePattern.Value == LinePatternValue.Dash)
                        {
                            usesDashedLine = true;
                            break;
                        }
                    }

                    // If any shape in the master uses a dashed line, update all its shapes' line color
                    if (usesDashedLine)
                    {
                        foreach (Shape shape in master.Shapes)
                        {
                            if (shape.Del == BOOL.True)
                                continue;

                            // Set the line color to red (hex format)
                            shape.Line.LineColor.Value = "#FF0000";
                        }
                    }
                }

                // Save the modified diagram to the output path
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}