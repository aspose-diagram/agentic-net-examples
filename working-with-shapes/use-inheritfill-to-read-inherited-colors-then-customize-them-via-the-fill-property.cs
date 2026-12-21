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

                    // Read inherited fill colors
                    string inheritedFore = shape.InheritFill.FillForegnd.Value;
                    string inheritedBack = shape.InheritFill.FillBkgnd.Value;
                    string inheritedPattern = shape.InheritFill.FillPattern.Value.ToString();

                    Console.WriteLine($"Shape ID {shape.ID}: Inherited Foreground = {inheritedFore}, Background = {inheritedBack}, Pattern = {inheritedPattern}");

                    // Customize the shape's fill
                    // Example: set solid green foreground and solid fill pattern
                    shape.Fill.FillForegnd.Value = "#00FF00"; // green
                    shape.Fill.FillPattern.Value = 1; // solid fill
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}