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

        // Verify that the input file exists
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
                // Get the first page (index 0)
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Aspose.Diagram.Page page = diagram.Pages[0];

                // Ensure the page has at least one shape
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The page contains no shapes.");
                    return;
                }

                // Retrieve the first shape (ID 1 is typical for the first shape)
                // Use GetShape with the shape ID; if ID 1 does not exist, fallback to the first shape in the collection
                Shape shape = null;
                try
                {
                    shape = page.Shapes.GetShape(1);
                }
                catch
                {
                    // Fallback: get the first shape from the collection
                    shape = page.Shapes[0];
                }

                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                {
                    Console.Error.WriteLine("The target shape is marked as deleted.");
                    return;
                }

                // Retrieve current line pattern
                var currentPattern = shape.Line.LinePattern.Value;
                Console.WriteLine($"Current line pattern: {currentPattern}");

                // Change line pattern to dotted style
                shape.Line.LinePattern.Value = LinePatternValue.Dot;

                // Verify the change
                var newPattern = shape.Line.LinePattern.Value;
                Console.WriteLine($"New line pattern set to: {newPattern}");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}