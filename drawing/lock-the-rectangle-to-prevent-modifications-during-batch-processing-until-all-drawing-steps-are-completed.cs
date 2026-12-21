using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;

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
                // Get the active page where shapes will be added
                Page page = diagram.ActivePage;

                // Draw a rectangle (pinX, pinY, width, height) and obtain its shape ID
                double rectPinX = 2.0;
                double rectPinY = 2.0;
                double rectWidth = 3.0;
                double rectHeight = 1.5;
                long rectShapeId = page.DrawRectangle(rectPinX, rectPinY, rectWidth, rectHeight);

                // Retrieve the rectangle shape object
                Shape rectShape = page.Shapes.GetShape(rectShapeId);

                // Lock the rectangle to prevent modifications during batch processing
                rectShape.Protection.LockMoveX.Value = BOOL.True;
                rectShape.Protection.LockMoveY.Value = BOOL.True;
                rectShape.Protection.LockWidth.Value = BOOL.True;
                rectShape.Protection.LockHeight.Value = BOOL.True;
                rectShape.Protection.LockRotate.Value = BOOL.True;
                rectShape.Protection.LockVtxEdit.Value = BOOL.True;

                // ----- Begin batch processing steps -----
                // Example additional drawing step: draw an ellipse on the same page
                double ellipsePinX = 5.0;
                double ellipsePinY = 2.0;
                double ellipseWidth = 2.0;
                double ellipseHeight = 1.0;
                page.DrawEllipse(ellipsePinX, ellipsePinY, ellipseWidth, ellipseHeight);
                // Additional steps could be added here
                // ----- End batch processing steps -----

                // Unlock the rectangle after all drawing steps are completed
                rectShape.Protection.LockMoveX.Value = BOOL.False;
                rectShape.Protection.LockMoveY.Value = BOOL.False;
                rectShape.Protection.LockWidth.Value = BOOL.False;
                rectShape.Protection.LockHeight.Value = BOOL.False;
                rectShape.Protection.LockRotate.Value = BOOL.False;
                rectShape.Protection.LockVtxEdit.Value = BOOL.False;

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}