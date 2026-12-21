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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Find the first non-deleted shape on the page
            Shape targetShape = null;
            foreach (Shape s in page.Shapes)
            {
                if (s.Del == BOOL.False)
                {
                    targetShape = s;
                    break;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine("No non-deleted shape found on the first page.");
                return;
            }

            // The requested EventShapeResized cell does not exist in Aspose.Diagram.
            // Use the available EventXFMod cell to apply a scaling formula that keeps the shape square.
            // The formula sets Width equal to Height whenever the shape geometry changes (e.g., resize).
            targetShape.Event.EventXFMod.Ufe.F = "SETF(Width, Height)";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}