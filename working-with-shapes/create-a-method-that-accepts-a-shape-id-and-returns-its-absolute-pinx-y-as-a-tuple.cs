using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Example shape ID – replace with the actual ID you need
                long shapeId = 1;

                // Retrieve absolute PinX/Y for the specified shape
                var (absPinX, absPinY) = GetAbsolutePinCoordinates(diagram, shapeId);

                // Output the result
                Console.WriteLine($"Shape ID {shapeId} absolute PinX: {absPinX}, PinY: {absPinY}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    /// <summary>
    /// Returns the absolute PinX and PinY coordinates of a shape identified by its ID.
    /// Handles nested group shapes by walking up the parent hierarchy.
    /// </summary>
    /// <param name="diagram">The loaded Diagram instance.</param>
    /// <param name="shapeId">The ID of the shape.</param>
    /// <returns>A tuple containing absolute PinX and PinY.</returns>
    static (double PinX, double PinY) GetAbsolutePinCoordinates(Diagram diagram, long shapeId)
    {
        // Locate the shape across all pages
        Shape targetShape = null;
        foreach (Page page in diagram.Pages)
        {
            targetShape = page.Shapes.GetShape(shapeId);
            if (targetShape != null)
                break;
        }

        if (targetShape == null)
        {
            Console.Error.WriteLine($"Shape with ID {shapeId} not found in the diagram.");
            return (0.0, 0.0);
        }

        // Start with the shape's own PinX/Y values
        double absX = targetShape.XForm.PinX.Value;
        double absY = targetShape.XForm.PinY.Value;

        // Walk up the parent hierarchy to compute absolute coordinates
        Shape current = targetShape;
        while (current.ParentShape != null)
        {
            Shape parent = current.ParentShape;

            // Apply the parent's transformation
            absX = parent.XForm.PinX.Value + (absX - parent.XForm.LocPinX.Value);
            absY = parent.XForm.PinY.Value + (absY - parent.XForm.LocPinY.Value);

            current = parent;
        }

        return (absX, absY);
    }
}