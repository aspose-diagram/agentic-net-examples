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

            // Get the first page (or any page you need)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            Page page = diagram.Pages[0];

            // Iterate through shapes to find a circle/ellipse shape
            bool shapeFound = false;
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];

                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Identify a circle/ellipse by its name (common names: "Ellipse", "Circle")
                string nameU = shape.NameU ?? string.Empty;
                if (nameU.IndexOf("Ellipse", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    nameU.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // Set line rounding to zero to achieve sharp (bevel-like) corners.
                    // Aspose.Diagram does not expose a direct LineJoin property; rounding is the closest alternative.
                    shape.Line.Rounding.Value = 0.0;

                    shapeFound = true;
                    break;
                }
            }

            if (!shapeFound)
            {
                Console.Error.WriteLine("No circle or ellipse shape was found in the diagram.");
                return;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}