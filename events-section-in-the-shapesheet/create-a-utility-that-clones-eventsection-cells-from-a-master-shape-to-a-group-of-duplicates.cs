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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Find the master shape (source of event formulas) by name; fallback to first shape
            Shape sourceShape = null;
            foreach (Shape shp in page.Shapes)
            {
                if (shp.NameU == "MasterShape")
                {
                    sourceShape = shp;
                    break;
                }
            }
            if (sourceShape == null && page.Shapes.Count > 0)
            {
                sourceShape = page.Shapes[0];
            }

            if (sourceShape == null)
            {
                Console.Error.WriteLine("No source shape found to copy events from.");
                return;
            }

            // Ensure the source shape has a master (required for AddShape)
            if (sourceShape.Master == null)
            {
                Console.Error.WriteLine("Source shape does not have an associated master.");
                return;
            }

            // Create duplicates of the source shape
            const int duplicateCount = 3;
            double offsetX = 2.0; // horizontal offset between duplicates
            double offsetY = 0.0; // vertical offset (none)

            Shape[] duplicateShapes = new Shape[duplicateCount];
            for (int i = 0; i < duplicateCount; i++)
            {
                // Calculate new position
                double newPinX = sourceShape.XForm.PinX.Value + (i + 1) * offsetX;
                double newPinY = sourceShape.XForm.PinY.Value + (i + 1) * offsetY;

                // Add a new shape based on the same master as the source shape
                long newShapeId = page.AddShape(newPinX, newPinY, sourceShape.Master.Name, false);

                // Retrieve the newly added shape
                Shape newShape = page.Shapes.GetShape(newShapeId);
                duplicateShapes[i] = newShape;

                // Clone event formulas from the source shape to the duplicate
                // EventDrop
                newShape.Event.EventDrop.Ufe.F = sourceShape.Event.EventDrop.Ufe.F;
                // EventDblClick
                newShape.Event.EventDblClick.Ufe.F = sourceShape.Event.EventDblClick.Ufe.F;
                // EventXFMod
                newShape.Event.EventXFMod.Ufe.F = sourceShape.Event.EventXFMod.Ufe.F;
                // EventMultiDrop
                newShape.Event.EventMultiDrop.Ufe.F = sourceShape.Event.EventMultiDrop.Ufe.F;
            }

            // Group the duplicate shapes together
            Shape groupShape = page.Shapes.Group(duplicateShapes);

            // Optionally, you could also copy the events to the group shape itself
            // (depending on desired behavior). Here we leave the group without events.

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}