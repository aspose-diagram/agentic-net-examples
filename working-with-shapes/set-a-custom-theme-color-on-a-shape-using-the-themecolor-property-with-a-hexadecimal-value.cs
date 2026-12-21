using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first page.
                Page page = diagram.Pages[0];

                // Ensure the page contains at least one shape.
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape.
                Shape shape = page.Shapes[0];

                // Skip the shape if it is marked as deleted.
                if (shape.Del == BOOL.True)
                {
                    Console.Error.WriteLine("The selected shape is marked as deleted.");
                    return;
                }

                // NOTE: Aspose.Diagram does not expose a ThemeColor property on Shape.
                // As a practical alternative, we set the fill foreground color, which
                // visually applies the desired color to the shape.
                // TODO: Replace with shape.ThemeColor = "#FF5733" if the API becomes available.
                shape.Fill.FillForegnd.Value = "#FF5733";

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}