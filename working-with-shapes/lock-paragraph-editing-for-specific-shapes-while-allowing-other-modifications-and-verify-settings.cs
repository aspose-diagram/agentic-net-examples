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
                // Define the shape name that should have paragraph editing locked
                const string targetShapeName = "LockParagraph";

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if this shape is the target for locking paragraph editing
                        if (shape.Name == targetShapeName)
                        {
                            // Lock paragraph (text) editing
                            shape.Protection.LockTextEdit.Value = BOOL.True;

                            // Ensure all other lock properties are disabled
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
                            shape.Protection.LockThemeColors.Value = BOOL.False;
                            shape.Protection.LockThemeEffects.Value = BOOL.False;
                            shape.Protection.LockVtxEdit.Value = BOOL.False;
                            shape.Protection.LockWidth.Value = BOOL.False;
                        }
                    }
                }

                // Verification: confirm that the target shapes have LockTextEdit enabled
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Name == targetShapeName)
                        {
                            bool isLocked = shape.Protection.LockTextEdit.Value == BOOL.True;
                            Console.WriteLine($"Shape ID {shape.ID} ('{shape.Name}') LockTextEdit = {isLocked}");
                            // Verify other locks are false
                            bool otherLocksClear =
                                shape.Protection.LockAspect.Value == BOOL.False &&
                                shape.Protection.LockBegin.Value == BOOL.False &&
                                shape.Protection.LockCalcWH.Value == BOOL.False &&
                                shape.Protection.LockCrop.Value == BOOL.False &&
                                shape.Protection.LockCustProp.Value == BOOL.False &&
                                shape.Protection.LockDelete.Value == BOOL.False &&
                                shape.Protection.LockEnd.Value == BOOL.False &&
                                shape.Protection.LockFormat.Value == BOOL.False &&
                                shape.Protection.LockFromGroupFormat.Value == BOOL.False &&
                                shape.Protection.LockGroup.Value == BOOL.False &&
                                shape.Protection.LockHeight.Value == BOOL.False &&
                                shape.Protection.LockMoveX.Value == BOOL.False &&
                                shape.Protection.LockMoveY.Value == BOOL.False &&
                                shape.Protection.LockRotate.Value == BOOL.False &&
                                shape.Protection.LockSelect.Value == BOOL.False &&
                                shape.Protection.LockThemeColors.Value == BOOL.False &&
                                shape.Protection.LockThemeEffects.Value == BOOL.False &&
                                shape.Protection.LockVtxEdit.Value == BOOL.False &&
                                shape.Protection.LockWidth.Value == BOOL.False;

                            Console.WriteLine($"Other locks cleared: {otherLocksClear}");
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}