using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram paths
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load first diagram
            using (Diagram firstDiagram = new Diagram(inputPath))
            {
                // Load second diagram
                using (Diagram secondDiagram = new Diagram(secondPath))
                {
                    // Compare document-level protection settings
                    CompareDocumentProtection(firstDiagram, secondDiagram);

                    // Compare shape-level protection settings page by page
                    CompareShapeProtection(firstDiagram, secondDiagram);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }

    // Compare global document protection flags
    private static void CompareDocumentProtection(Diagram first, Diagram second)
    {
        // ProtectBkgnds
        if (first.DocumentSettings.ProtectBkgnds != second.DocumentSettings.ProtectBkgnds)
        {
            Console.WriteLine($"ProtectBkgnds mismatch: first={first.DocumentSettings.ProtectBkgnds}, second={second.DocumentSettings.ProtectBkgnds}");
        }

        // ProtectMasters
        if (first.DocumentSettings.ProtectMasters != second.DocumentSettings.ProtectMasters)
        {
            Console.WriteLine($"ProtectMasters mismatch: first={first.DocumentSettings.ProtectMasters}, second={second.DocumentSettings.ProtectMasters}");
        }

        // ProtectShapes
        if (first.DocumentSettings.ProtectShapes != second.DocumentSettings.ProtectShapes)
        {
            Console.WriteLine($"ProtectShapes mismatch: first={first.DocumentSettings.ProtectShapes}, second={second.DocumentSettings.ProtectShapes}");
        }

        // ProtectStyles
        if (first.DocumentSettings.ProtectStyles != second.DocumentSettings.ProtectStyles)
        {
            Console.WriteLine($"ProtectStyles mismatch: first={first.DocumentSettings.ProtectStyles}, second={second.DocumentSettings.ProtectStyles}");
        }
    }

    // Compare shape-level protection settings
    private static void CompareShapeProtection(Diagram first, Diagram second)
    {
        // Iterate through pages by index
        for (int pageIndex = 0; pageIndex < first.Pages.Count; pageIndex++)
        {
            // Ensure second diagram has the same number of pages
            if (pageIndex >= second.Pages.Count)
            {
                Console.WriteLine($"Second diagram missing page index {pageIndex}");
                continue;
            }

            Page firstPage = first.Pages[pageIndex];
            Page secondPage = second.Pages[pageIndex];

            // Iterate through shapes in the first page
            foreach (Shape firstShape in firstPage.Shapes)
            {
                // Skip deleted shapes
                if (firstShape.Del == BOOL.True)
                    continue;

                // Try to find matching shape by ID in the second page
                Shape? secondShape = null;
                try
                {
                    secondShape = secondPage.Shapes.GetShape(firstShape.ID);
                }
                catch
                {
                    // Shape not found
                }

                if (secondShape == null || secondShape.Del == BOOL.True)
                {
                    Console.WriteLine($"Shape ID {firstShape.ID} on page {pageIndex} missing or deleted in second diagram.");
                    continue;
                }

                // Compare each lock property
                CompareLockProperty("LockAspect", firstShape, secondShape, s => s.Protection.LockAspect.Value);
                CompareLockProperty("LockBegin", firstShape, secondShape, s => s.Protection.LockBegin.Value);
                CompareLockProperty("LockCalcWH", firstShape, secondShape, s => s.Protection.LockCalcWH.Value);
                CompareLockProperty("LockCrop", firstShape, secondShape, s => s.Protection.LockCrop.Value);
                CompareLockProperty("LockCustProp", firstShape, secondShape, s => s.Protection.LockCustProp.Value);
                CompareLockProperty("LockDelete", firstShape, secondShape, s => s.Protection.LockDelete.Value);
                CompareLockProperty("LockEnd", firstShape, secondShape, s => s.Protection.LockEnd.Value);
                CompareLockProperty("LockFormat", firstShape, secondShape, s => s.Protection.LockFormat.Value);
                CompareLockProperty("LockFromGroupFormat", firstShape, secondShape, s => s.Protection.LockFromGroupFormat.Value);
                CompareLockProperty("LockGroup", firstShape, secondShape, s => s.Protection.LockGroup.Value);
                CompareLockProperty("LockHeight", firstShape, secondShape, s => s.Protection.LockHeight.Value);
                CompareLockProperty("LockMoveX", firstShape, secondShape, s => s.Protection.LockMoveX.Value);
                CompareLockProperty("LockMoveY", firstShape, secondShape, s => s.Protection.LockMoveY.Value);
                CompareLockProperty("LockRotate", firstShape, secondShape, s => s.Protection.LockRotate.Value);
                CompareLockProperty("LockSelect", firstShape, secondShape, s => s.Protection.LockSelect.Value);
                CompareLockProperty("LockTextEdit", firstShape, secondShape, s => s.Protection.LockTextEdit.Value);
                CompareLockProperty("LockThemeColors", firstShape, secondShape, s => s.Protection.LockThemeColors.Value);
                CompareLockProperty("LockThemeEffects", firstShape, secondShape, s => s.Protection.LockThemeEffects.Value);
                CompareLockProperty("LockVtxEdit", firstShape, secondShape, s => s.Protection.LockVtxEdit.Value);
                CompareLockProperty("LockWidth", firstShape, secondShape, s => s.Protection.LockWidth.Value);
            }
        }
    }

    // Helper to compare a specific lock property and report mismatches
    private static void CompareLockProperty(string propertyName, Shape firstShape, Shape secondShape, Func<Shape, BOOL> getter)
    {
        BOOL firstValue = getter(firstShape);
        BOOL secondValue = getter(secondShape);
        if (firstValue != secondValue)
        {
            Console.WriteLine($"Shape ID {firstShape.ID} property {propertyName} mismatch: first={firstValue}, second={secondValue}");
        }
    }
}