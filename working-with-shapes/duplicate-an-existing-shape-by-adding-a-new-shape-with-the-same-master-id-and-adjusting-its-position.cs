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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Flag to indicate whether a shape was duplicated
                bool duplicated = false;

                // Iterate through pages to find the first non-deleted shape
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has an associated master
                        if (shape.Master == null)
                            continue;

                        // Retrieve master name to reuse for the new shape
                        string masterName = shape.Master.Name;

                        // Get original shape position
                        double origPinX = shape.XForm.PinX.Value;
                        double origPinY = shape.XForm.PinY.Value;

                        // Define offset for the duplicated shape (e.g., 2 inches right and down)
                        double offsetX = 2.0;
                        double offsetY = 2.0;

                        // Calculate new position
                        double newPinX = origPinX + offsetX;
                        double newPinY = origPinY + offsetY;

                        // Add a new shape with the same master at the new position
                        long newShapeId = page.AddShape(newPinX, newPinY, masterName);

                        // Optionally retrieve the newly added shape for further adjustments
                        Shape newShape = page.Shapes.GetShape(newShapeId);
                        // Example: ensure the new shape is not marked as deleted
                        newShape.Del = BOOL.False;

                        duplicated = true;
                        // Break after duplicating one shape
                        break;
                    }

                    if (duplicated)
                        break;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}