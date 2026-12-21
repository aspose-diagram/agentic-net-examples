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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least five pages (zero‑based index 4)
            if (diagram.Pages.Count < 5)
            {
                Console.Error.WriteLine("The diagram does not contain a fifth page.");
                return;
            }

            // Get page five (index 4)
            Page page = diagram.Pages[4];

            // Angle in radians for -30 degrees
            double angleRad = -30.0 * Math.PI / 180.0;

            // Rotate the text of each shape on the page
            foreach (Shape shape in page.Shapes)
            {
                // Skip deleted shapes
                if (shape.Del == BOOL.True)
                    continue;

                // Set text rotation angle (radians)
                shape.TextXForm.TxtAngle.Value = angleRad;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}