using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the original diagram inside a using block
            using (Diagram originalDiagram = new Diagram(inputPath))
            {
                // Clone the diagram by saving to a memory stream and reloading
                Diagram clonedDiagram;
                using (MemoryStream ms = new MemoryStream())
                {
                    originalDiagram.Save(ms, SaveFileFormat.Vsdx);
                    ms.Position = 0;
                    clonedDiagram = new Diagram(ms);
                }

                bool hasMismatch = false;

                // Iterate through all pages
                for (int pageIndex = 0; pageIndex < originalDiagram.Pages.Count; pageIndex++)
                {
                    Page originalPage = originalDiagram.Pages[pageIndex];
                    Page clonedPage = clonedDiagram.Pages[pageIndex];

                    // Iterate through each shape on the original page
                    foreach (Shape originalShape in originalPage.Shapes)
                    {
                        // Retrieve the corresponding shape in the cloned diagram by ID
                        Shape clonedShape = clonedPage.Shapes.GetShape(originalShape.ID);
                        if (clonedShape == null)
                        {
                            Console.WriteLine($"Shape with ID {originalShape.ID} not found in cloned diagram (page {pageIndex}).");
                            hasMismatch = true;
                            continue;
                        }

                        // Compare inherited fill properties
                        CompareCellValue("FillForegnd", originalShape.InheritFill.FillForegnd.Value, clonedShape.InheritFill.FillForegnd.Value, originalShape.ID, pageIndex, ref hasMismatch);
                        CompareCellValue("FillBkgnd", originalShape.InheritFill.FillBkgnd.Value, clonedShape.InheritFill.FillBkgnd.Value, originalShape.ID, pageIndex, ref hasMismatch);
                        CompareCellValue("FillPattern", originalShape.InheritFill.FillPattern.Value, clonedShape.InheritFill.FillPattern.Value, originalShape.ID, pageIndex, ref hasMismatch);
                        CompareCellValue("FillForegndTrans", originalShape.InheritFill.FillForegndTrans.Value, clonedShape.InheritFill.FillForegndTrans.Value, originalShape.ID, pageIndex, ref hasMismatch);
                        CompareCellValue("FillBkgndTrans", originalShape.InheritFill.FillBkgndTrans.Value, clonedShape.InheritFill.FillBkgndTrans.Value, originalShape.ID, pageIndex, ref hasMismatch);
                    }
                }

                if (hasMismatch)
                {
                    throw new Exception("Fill inheritance values differ between original and cloned diagrams.");
                }
                else
                {
                    Console.WriteLine("All fill inheritance values are consistent between original and cloned diagrams.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper method to compare two cell values and report mismatches
    static void CompareCellValue(string propertyName, object originalValue, object clonedValue, long shapeId, int pageIndex, ref bool hasMismatch)
    {
        string origStr = originalValue?.ToString() ?? string.Empty;
        string cloneStr = clonedValue?.ToString() ?? string.Empty;

        if (!origStr.Equals(cloneStr, StringComparison.Ordinal))
        {
            Console.WriteLine($"Mismatch on page {pageIndex}, shape ID {shapeId}, property {propertyName}: original='{origStr}' vs cloned='{cloneStr}'.");
            hasMismatch = true;
        }
    }
}