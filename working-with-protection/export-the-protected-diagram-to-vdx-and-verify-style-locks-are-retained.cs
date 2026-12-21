using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input protected Visio diagram
        string inputPath = "protected.vsdx";
        // Output VDX file
        string outputPath = "output.vdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Export the protected diagram to VDX
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                diagram.Save(outputPath, SaveFileFormat.Vdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export to VDX: {ex.Message}");
            return;
        }

        // Verify that style (protection) locks are retained after export
        try
        {
            using (Diagram original = new Diagram(inputPath))
            using (Diagram exported = new Diagram(outputPath))
            {
                bool allLocksMatch = true;

                // Ensure both diagrams have the same number of pages
                if (original.Pages.Count != exported.Pages.Count)
                {
                    Console.Error.WriteLine("Page count mismatch between original and exported diagrams.");
                    allLocksMatch = false;
                }
                else
                {
                    // Iterate through pages
                    for (int p = 0; p < original.Pages.Count; p++)
                    {
                        Page originalPage = original.Pages[p];
                        Page exportedPage = exported.Pages[p];

                        // Ensure both pages have the same number of shapes
                        if (originalPage.Shapes.Count != exportedPage.Shapes.Count)
                        {
                            Console.Error.WriteLine($"Shape count mismatch on page {p + 1}.");
                            allLocksMatch = false;
                            continue;
                        }

                        // Iterate through shapes on the page
                        for (int s = 0; s < originalPage.Shapes.Count; s++)
                        {
                            Shape originalShape = originalPage.Shapes[s];
                            Shape exportedShape = exportedPage.Shapes[s];

                            // Compare protection lock properties
                            if (!ShapeLocksEqual(originalShape, exportedShape))
                            {
                                allLocksMatch = false;
                                Console.Error.WriteLine($"Lock mismatch on page {p + 1}, shape {s + 1} (ID {originalShape.ID}).");
                            }
                        }
                    }
                }

                if (allLocksMatch)
                {
                    Console.WriteLine("All style locks are retained after export to VDX.");
                }
                else
                {
                    Console.Error.WriteLine("Some style locks were not retained after export.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }

    // Helper method to compare all protection lock properties of two shapes
    private static bool ShapeLocksEqual(Shape original, Shape exported)
    {
        // If either shape lacks a Protection object, treat as mismatch
        if (original.Protection == null || exported.Protection == null)
            return false;

        return
            original.Protection.LockAspect.Value == exported.Protection.LockAspect.Value &&
            original.Protection.LockBegin.Value == exported.Protection.LockBegin.Value &&
            original.Protection.LockCalcWH.Value == exported.Protection.LockCalcWH.Value &&
            original.Protection.LockCrop.Value == exported.Protection.LockCrop.Value &&
            original.Protection.LockCustProp.Value == exported.Protection.LockCustProp.Value &&
            original.Protection.LockDelete.Value == exported.Protection.LockDelete.Value &&
            original.Protection.LockEnd.Value == exported.Protection.LockEnd.Value &&
            original.Protection.LockFormat.Value == exported.Protection.LockFormat.Value &&
            original.Protection.LockFromGroupFormat.Value == exported.Protection.LockFromGroupFormat.Value &&
            original.Protection.LockGroup.Value == exported.Protection.LockGroup.Value &&
            original.Protection.LockHeight.Value == exported.Protection.LockHeight.Value &&
            original.Protection.LockMoveX.Value == exported.Protection.LockMoveX.Value &&
            original.Protection.LockMoveY.Value == exported.Protection.LockMoveY.Value &&
            original.Protection.LockRotate.Value == exported.Protection.LockRotate.Value &&
            original.Protection.LockSelect.Value == exported.Protection.LockSelect.Value &&
            original.Protection.LockTextEdit.Value == exported.Protection.LockTextEdit.Value &&
            original.Protection.LockThemeColors.Value == exported.Protection.LockThemeColors.Value &&
            original.Protection.LockThemeEffects.Value == exported.Protection.LockThemeEffects.Value &&
            original.Protection.LockVtxEdit.Value == exported.Protection.LockVtxEdit.Value &&
            original.Protection.LockWidth.Value == exported.Protection.LockWidth.Value;
    }
}