using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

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

            // ID of the group shape to analyze (replace with actual ID as needed)
            long groupShapeId = 100;

            // Retrieve the group shape from the active page
            Shape groupShape = diagram.ActivePage.Shapes.GetShape(groupShapeId);

            // Ensure the shape is a group
            if (groupShape.Type != TypeValue.Group)
            {
                Console.Error.WriteLine($"Shape with ID {groupShapeId} is not a group.");
                return;
            }

            // Initialize bounding box extremes
            double minX = double.MaxValue;
            double maxX = double.MinValue;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            // Iterate through each child shape within the group
            foreach (Shape child in groupShape.Shapes)
            {
                // Skip logically deleted shapes
                if (child.Del == BOOL.True)
                    continue;

                // Calculate absolute PinX/Y for the child shape
                double absolutePinX = groupShape.XForm.PinX.Value + child.XForm.PinX.Value - groupShape.XForm.LocPinX.Value;
                double absolutePinY = groupShape.XForm.PinY.Value + child.XForm.PinY.Value - groupShape.XForm.LocPinY.Value;

                // Retrieve child dimensions
                double width = child.XForm.Width.Value;
                double height = child.XForm.Height.Value;

                // Determine child extents
                double left = absolutePinX - width / 2.0;
                double right = absolutePinX + width / 2.0;
                double bottom = absolutePinY - height / 2.0;
                double top = absolutePinY + height / 2.0;

                // Update bounding box
                if (left < minX) minX = left;
                if (right > maxX) maxX = right;
                if (bottom < minY) minY = bottom;
                if (top > maxY) maxY = top;
            }

            // Output the calculated bounding box
            Console.WriteLine("Bounding Box of Group Shape:");
            Console.WriteLine($"Left   : {minX}");
            Console.WriteLine($"Right  : {maxX}");
            Console.WriteLine($"Bottom : {minY}");
            Console.WriteLine($"Top    : {maxY}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}