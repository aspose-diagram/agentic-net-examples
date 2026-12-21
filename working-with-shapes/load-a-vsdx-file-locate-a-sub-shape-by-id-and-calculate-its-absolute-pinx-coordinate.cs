using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path.
        string inputPath = "input.vsdx";

        // Guard against missing input file.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // ID of the sub‑shape whose absolute PinX we want to calculate.
        long subShapeId = 1; // Replace with the actual shape ID.

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Access the first page (adjust if needed).
            Page page = diagram.Pages[0];

            // Retrieve the sub‑shape by its ID.
            Shape subShape = page.Shapes.GetShape(subShapeId);
            if (subShape == null)
            {
                Console.Error.WriteLine($"Shape with ID {subShapeId} not found.");
                return;
            }

            // Skip logically deleted shapes.
            if (subShape.Del == BOOL.True)
            {
                Console.Error.WriteLine($"Shape with ID {subShapeId} is deleted.");
                return;
            }

            double absolutePinX;

            // If the shape has a parent (i.e., it is a sub‑shape of a group), calculate absolute PinX.
            Shape parentShape = subShape.ParentShape;
            if (parentShape != null && parentShape.Del == BOOL.False)
            {
                // Absolute PinX = parent PinX + child PinX - parent LocPinX
                absolutePinX = parentShape.XForm.PinX.Value
                               + subShape.XForm.PinX.Value
                               - parentShape.XForm.LocPinX.Value;
            }
            else
            {
                // No parent; the PinX is already absolute.
                absolutePinX = subShape.XForm.PinX.Value;
            }

            // Output the calculated absolute PinX.
            Console.WriteLine($"Absolute PinX of shape ID {subShapeId}: {absolutePinX}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}