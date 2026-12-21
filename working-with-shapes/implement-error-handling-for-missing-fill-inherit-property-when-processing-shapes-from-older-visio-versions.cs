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

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Iterate through all pages and shapes
        foreach (Page page in diagram.Pages)
        {
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                try
                {
                    // Attempt to access the InheritFill property
                    var inheritFill = shape.InheritFill;

                    if (inheritFill != null)
                    {
                        // Example: output some inherited fill values
                        Console.WriteLine($"Shape ID {shape.ID} - Inherit Fill Foreground: {inheritFill.FillForegnd.Value}");
                        Console.WriteLine($"Shape ID {shape.ID} - Inherit Fill Background: {inheritFill.FillBkgnd.Value}");
                        Console.WriteLine($"Shape ID {shape.ID} - Inherit Fill Pattern: {inheritFill.FillPattern.Value}");
                    }
                    else
                    {
                        // Property exists but contains no data (older Visio version)
                        Console.Error.WriteLine($"Shape ID {shape.ID} has no InheritFill data (property is null).");
                    }
                }
                catch (Exception ex)
                {
                    // Handle cases where the property is missing or inaccessible
                    Console.Error.WriteLine($"Error accessing InheritFill for shape ID {shape.ID}: {ex.Message}");
                }
            }
        }

        // Save the diagram (unchanged) to the output path
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}