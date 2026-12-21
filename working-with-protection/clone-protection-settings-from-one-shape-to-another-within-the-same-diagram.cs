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

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Names of the source and target shapes
            string sourceShapeName = "SourceShape";
            string targetShapeName = "TargetShape";

            Shape? sourceShape = null;
            Shape? targetShape = null;

            // Locate the source and target shapes by NameU
            foreach (Page page in diagram.Pages)
            {
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];
                    if (shape.NameU == sourceShapeName)
                        sourceShape = shape;
                    else if (shape.NameU == targetShapeName)
                        targetShape = shape;

                    if (sourceShape != null && targetShape != null)
                        break;
                }
                if (sourceShape != null && targetShape != null)
                    break;
            }

            // Validate that both shapes were found
            if (sourceShape == null)
            {
                Console.Error.WriteLine($"Source shape \"{sourceShapeName}\" not found.");
                return;
            }
            if (targetShape == null)
            {
                Console.Error.WriteLine($"Target shape \"{targetShapeName}\" not found.");
                return;
            }

            // Clone protection settings from source to target
            targetShape.Protection.LockAspect.Value = sourceShape.Protection.LockAspect.Value;
            targetShape.Protection.LockBegin.Value = sourceShape.Protection.LockBegin.Value;
            targetShape.Protection.LockCalcWH.Value = sourceShape.Protection.LockCalcWH.Value;
            targetShape.Protection.LockCrop.Value = sourceShape.Protection.LockCrop.Value;
            targetShape.Protection.LockCustProp.Value = sourceShape.Protection.LockCustProp.Value;
            targetShape.Protection.LockDelete.Value = sourceShape.Protection.LockDelete.Value;
            targetShape.Protection.LockEnd.Value = sourceShape.Protection.LockEnd.Value;
            targetShape.Protection.LockFormat.Value = sourceShape.Protection.LockFormat.Value;
            targetShape.Protection.LockFromGroupFormat.Value = sourceShape.Protection.LockFromGroupFormat.Value;
            targetShape.Protection.LockGroup.Value = sourceShape.Protection.LockGroup.Value;
            targetShape.Protection.LockHeight.Value = sourceShape.Protection.LockHeight.Value;
            targetShape.Protection.LockMoveX.Value = sourceShape.Protection.LockMoveX.Value;
            targetShape.Protection.LockMoveY.Value = sourceShape.Protection.LockMoveY.Value;
            targetShape.Protection.LockRotate.Value = sourceShape.Protection.LockRotate.Value;
            targetShape.Protection.LockSelect.Value = sourceShape.Protection.LockSelect.Value;
            targetShape.Protection.LockTextEdit.Value = sourceShape.Protection.LockTextEdit.Value;
            targetShape.Protection.LockThemeColors.Value = sourceShape.Protection.LockThemeColors.Value;
            targetShape.Protection.LockThemeEffects.Value = sourceShape.Protection.LockThemeEffects.Value;
            targetShape.Protection.LockVtxEdit.Value = sourceShape.Protection.LockVtxEdit.Value;
            targetShape.Protection.LockWidth.Value = sourceShape.Protection.LockWidth.Value;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}