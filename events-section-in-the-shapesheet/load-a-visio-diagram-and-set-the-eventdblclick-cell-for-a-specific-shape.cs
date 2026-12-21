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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Identifier of the shape to modify (change as needed)
        string targetShapeName = "MyShape";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume the shape is on the first page
            Page page = diagram.Pages[0];

            // Find the shape by its NameU property
            Shape? targetShape = null;
            for (int i = 0; i < page.Shapes.Count; i++)
            {
                Shape shape = page.Shapes[i];
                if (shape.NameU == targetShapeName)
                {
                    targetShape = shape;
                    break;
                }
            }

            if (targetShape == null)
            {
                Console.Error.WriteLine($"Shape with name \"{targetShapeName}\" not found on the first page.");
                return;
            }

            // Set the EventDblClick cell formula
            // Example formula: call a macro named ShowAlert
            targetShape.Event.EventDblClick.Ufe.F = "CALLTHIS(\"ShowAlert\")";

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}