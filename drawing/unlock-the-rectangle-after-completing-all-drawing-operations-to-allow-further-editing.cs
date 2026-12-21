using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output Visio file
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
                // Get the active page
                Page page = diagram.ActivePage;

                // Draw a rectangle on the page
                double pinX = 1.0;   // X coordinate of the lower-left corner
                double pinY = 1.0;   // Y coordinate of the lower-left corner
                double width = 2.0; // Width of the rectangle
                double height = 1.0; // Height of the rectangle
                long rectId = page.DrawRectangle(pinX, pinY, width, height);

                // Retrieve the rectangle shape
                Shape rectShape = page.Shapes.GetShape(rectId);

                // Unlock all protection properties of the rectangle
                rectShape.Protection.LockAspect.Value = BOOL.False;
                rectShape.Protection.LockBegin.Value = BOOL.False;
                rectShape.Protection.LockCalcWH.Value = BOOL.False;
                rectShape.Protection.LockCrop.Value = BOOL.False;
                rectShape.Protection.LockCustProp.Value = BOOL.False;
                rectShape.Protection.LockDelete.Value = BOOL.False;
                rectShape.Protection.LockEnd.Value = BOOL.False;
                rectShape.Protection.LockFormat.Value = BOOL.False;
                rectShape.Protection.LockFromGroupFormat.Value = BOOL.False;
                rectShape.Protection.LockGroup.Value = BOOL.False;
                rectShape.Protection.LockHeight.Value = BOOL.False;
                rectShape.Protection.LockMoveX.Value = BOOL.False;
                rectShape.Protection.LockMoveY.Value = BOOL.False;
                rectShape.Protection.LockRotate.Value = BOOL.False;
                rectShape.Protection.LockSelect.Value = BOOL.False;
                rectShape.Protection.LockTextEdit.Value = BOOL.False;
                rectShape.Protection.LockThemeColors.Value = BOOL.False;
                rectShape.Protection.LockThemeEffects.Value = BOOL.False;
                rectShape.Protection.LockVtxEdit.Value = BOOL.False;
                rectShape.Protection.LockWidth.Value = BOOL.False;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}