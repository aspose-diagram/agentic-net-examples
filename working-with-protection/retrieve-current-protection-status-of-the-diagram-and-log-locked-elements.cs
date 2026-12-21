using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Log document‑level protection settings
                Console.WriteLine("Document Protection Status:");
                Console.WriteLine($"ProtectBkgnds: {diagram.DocumentSettings.ProtectBkgnds}");
                Console.WriteLine($"ProtectMasters: {diagram.DocumentSettings.ProtectMasters}");
                Console.WriteLine($"ProtectShapes: {diagram.DocumentSettings.ProtectShapes}");
                Console.WriteLine($"ProtectStyles: {diagram.DocumentSettings.ProtectStyles}");
                Console.WriteLine();

                // Iterate through pages and shapes to find locked elements
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Collect names of protection flags that are set to TRUE
                        List<string> lockedProps = new List<string>();

                        if (shape.Protection.LockAspect.Value == BOOL.True) lockedProps.Add("LockAspect");
                        if (shape.Protection.LockBegin.Value == BOOL.True) lockedProps.Add("LockBegin");
                        if (shape.Protection.LockCalcWH.Value == BOOL.True) lockedProps.Add("LockCalcWH");
                        if (shape.Protection.LockCrop.Value == BOOL.True) lockedProps.Add("LockCrop");
                        if (shape.Protection.LockCustProp.Value == BOOL.True) lockedProps.Add("LockCustProp");
                        if (shape.Protection.LockDelete.Value == BOOL.True) lockedProps.Add("LockDelete");
                        if (shape.Protection.LockEnd.Value == BOOL.True) lockedProps.Add("LockEnd");
                        if (shape.Protection.LockFormat.Value == BOOL.True) lockedProps.Add("LockFormat");
                        if (shape.Protection.LockFromGroupFormat.Value == BOOL.True) lockedProps.Add("LockFromGroupFormat");
                        if (shape.Protection.LockGroup.Value == BOOL.True) lockedProps.Add("LockGroup");
                        if (shape.Protection.LockHeight.Value == BOOL.True) lockedProps.Add("LockHeight");
                        if (shape.Protection.LockMoveX.Value == BOOL.True) lockedProps.Add("LockMoveX");
                        if (shape.Protection.LockMoveY.Value == BOOL.True) lockedProps.Add("LockMoveY");
                        if (shape.Protection.LockRotate.Value == BOOL.True) lockedProps.Add("LockRotate");
                        if (shape.Protection.LockSelect.Value == BOOL.True) lockedProps.Add("LockSelect");
                        if (shape.Protection.LockTextEdit.Value == BOOL.True) lockedProps.Add("LockTextEdit");
                        if (shape.Protection.LockThemeColors.Value == BOOL.True) lockedProps.Add("LockThemeColors");
                        if (shape.Protection.LockThemeEffects.Value == BOOL.True) lockedProps.Add("LockThemeEffects");
                        if (shape.Protection.LockVtxEdit.Value == BOOL.True) lockedProps.Add("LockVtxEdit");
                        if (shape.Protection.LockWidth.Value == BOOL.True) lockedProps.Add("LockWidth");

                        // If any protection is active, log the shape information
                        if (lockedProps.Count > 0)
                        {
                            Console.WriteLine($"Shape ID {shape.ID}, Name \"{shape.Name}\" has locked properties: {string.Join(", ", lockedProps)}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}