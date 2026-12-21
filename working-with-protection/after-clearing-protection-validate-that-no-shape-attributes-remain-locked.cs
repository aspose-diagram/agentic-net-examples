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

            // -----------------------------------------------------------------
            // Clear document‑level protection flags
            // -----------------------------------------------------------------
            diagram.DocumentSettings.ProtectBkgnds = BOOL.False;
            diagram.DocumentSettings.ProtectMasters = BOOL.False;
            diagram.DocumentSettings.ProtectShapes = BOOL.False;
            diagram.DocumentSettings.ProtectStyles = BOOL.False;

            // -----------------------------------------------------------------
            // Iterate through all pages and shapes to clear shape protection
            // -----------------------------------------------------------------
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Clear each lock property on the shape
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

            // -----------------------------------------------------------------
            // Validation: ensure no protection flags remain set
            // -----------------------------------------------------------------
            bool anyLocked = false;

            // Validate document‑level protection
            if (diagram.DocumentSettings.ProtectBkgnds != BOOL.False ||
                diagram.DocumentSettings.ProtectMasters != BOOL.False ||
                diagram.DocumentSettings.ProtectShapes != BOOL.False ||
                diagram.DocumentSettings.ProtectStyles != BOOL.False)
            {
                Console.Error.WriteLine("Document-level protection flags are not fully cleared.");
                anyLocked = true;
            }

            // Validate each shape's lock properties
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.True)
                        continue;

                    // Helper local function to check a lock property
                    void CheckLock(string name, BOOL value)
                    {
                        if (value != BOOL.False)
                        {
                            Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.Name} has lock '{name}' still enabled.");
                            anyLocked = true;
                        }
                    }

                    CheckLock("LockAspect", shape.Protection.LockAspect.Value);
                    CheckLock("LockBegin", shape.Protection.LockBegin.Value);
                    CheckLock("LockCalcWH", shape.Protection.LockCalcWH.Value);
                    CheckLock("LockCrop", shape.Protection.LockCrop.Value);
                    CheckLock("LockCustProp", shape.Protection.LockCustProp.Value);
                    CheckLock("LockDelete", shape.Protection.LockDelete.Value);
                    CheckLock("LockEnd", shape.Protection.LockEnd.Value);
                    CheckLock("LockFormat", shape.Protection.LockFormat.Value);
                    CheckLock("LockFromGroupFormat", shape.Protection.LockFromGroupFormat.Value);
                    CheckLock("LockGroup", shape.Protection.LockGroup.Value);
                    CheckLock("LockHeight", shape.Protection.LockHeight.Value);
                    CheckLock("LockMoveX", shape.Protection.LockMoveX.Value);
                    CheckLock("LockMoveY", shape.Protection.LockMoveY.Value);
                    CheckLock("LockRotate", shape.Protection.LockRotate.Value);
                    CheckLock("LockSelect", shape.Protection.LockSelect.Value);
                    CheckLock("LockTextEdit", shape.Protection.LockTextEdit.Value);
                    CheckLock("LockThemeColors", shape.Protection.LockThemeColors.Value);
                    CheckLock("LockThemeEffects", shape.Protection.LockThemeEffects.Value);
                    CheckLock("LockVtxEdit", shape.Protection.LockVtxEdit.Value);
                    CheckLock("LockWidth", shape.Protection.LockWidth.Value);
                }
            }

            if (anyLocked)
            {
                throw new Exception("Validation failed: some protection flags remain set.");
            }

            // -----------------------------------------------------------------
            // Save the cleaned diagram
            // -----------------------------------------------------------------
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}