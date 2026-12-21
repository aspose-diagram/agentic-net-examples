using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape has an associated master
                    if (shape.Master == null)
                    {
                        Console.WriteLine($"Shape ID {shape.ID} has no master; cannot determine fill inheritance.");
                        continue;
                    }

                    // Retrieve the fill foreground color of the shape and its inherited fill
                    string shapeFillForegnd = shape.Fill.FillForegnd.Value;
                    string inheritFillForegnd = shape.InheritFill.FillForegnd.Value;

                    // Determine if the shape inherits fill formatting from its master
                    bool inheritsFill = string.Equals(shapeFillForegnd, inheritFillForegnd, StringComparison.OrdinalIgnoreCase);

                    // Output the result
                    Console.WriteLine($"Shape ID {shape.ID} (Master: {shape.Master.Name}) inherits fill: {inheritsFill}");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}