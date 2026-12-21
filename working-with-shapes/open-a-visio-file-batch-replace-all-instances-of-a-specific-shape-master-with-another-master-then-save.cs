using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Name of the master to be replaced
        string oldMasterName = "OldMaster";
        // Name of the master to replace with
        string newMasterName = "NewMaster";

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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape uses the old master
                    if (shape.Master != null && shape.Master.Name == oldMasterName)
                    {
                        // Preserve position and size
                        double pinX = shape.XForm.PinX.Value;
                        double pinY = shape.XForm.PinY.Value;
                        double width = shape.XForm.Width.Value;
                        double height = shape.XForm.Height.Value;

                        // Mark the old shape as deleted
                        shape.Del = BOOL.True;

                        // Add a new shape using the new master at the same location and size
                        // The fourth argument 'isCalculate' is set to false as per API
                        long newShapeId = page.AddShape(pinX, pinY, width, height, newMasterName, false);

                        // Optionally, retrieve the newly added shape for further adjustments
                        // Shape newShape = page.Shapes.GetShape(newShapeId);
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}