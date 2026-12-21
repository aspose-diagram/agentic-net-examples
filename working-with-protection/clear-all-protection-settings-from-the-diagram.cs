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
                // Clear document‑level protection settings
                diagram.DocumentSettings.ProtectBkgnds = BOOL.False;
                diagram.DocumentSettings.ProtectMasters = BOOL.False;
                diagram.DocumentSettings.ProtectShapes = BOOL.False;
                diagram.DocumentSettings.ProtectStyles = BOOL.False;

                // Iterate through all pages
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through all shapes on the current page
                    for (int shapeIndex = 0; shapeIndex < page.Shapes.Count; shapeIndex++)
                    {
                        Shape shape = page.Shapes[shapeIndex];

                        // Ensure the Protection object is available
                        if (shape.Protection != null)
                        {
                            // Clear all shape‑level protection flags
                            shape.Protection.LockAspect.Value = BOOL.False;
                            shape.Protection.LockBegin.Value = BOOL.False;
                            shape.Protection.LockCalcWH.Value = BOOL.False;
                            shape.Protection.LockCrop.Value = BOOL.False;
                            shape.Protection.LockCustProp.Value = BOOL.False;
                            shape.Protection.LockDelete.Value = BOOL.False;
                            shape.Protection.LockEnd.Value = BOOL.False;
                            shape.Protection.LockFormat.Value = BOOL.False;
                            shape.Protection.LockFromGroupFormat.Value = BOOL.False;
                            shape.Protection.LockGroup.Value = BOOL.False;
                            shape.Protection.LockHeight.Value = BOOL.False;
                            shape.Protection.LockMoveX.Value = BOOL.False;
                            shape.Protection.LockMoveY.Value = BOOL.False;
                            shape.Protection.LockRotate.Value = BOOL.False;
                            shape.Protection.LockSelect.Value = BOOL.False;
                            shape.Protection.LockTextEdit.Value = BOOL.False;
                            shape.Protection.LockThemeColors.Value = BOOL.False;
                            shape.Protection.LockThemeEffects.Value = BOOL.False;
                            shape.Protection.LockVtxEdit.Value = BOOL.False;
                            shape.Protection.LockWidth.Value = BOOL.False;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}