using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Locate the layer named "ReadOnly" (layers are stored in each page's PageSheet)
                Layer readOnlyLayer = null;
                foreach (Page page in diagram.Pages)
                {
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name != null && layer.Name.Value == "ReadOnly")
                        {
                            readOnlyLayer = layer;
                            break;
                        }
                    }
                    if (readOnlyLayer != null)
                        break;
                }

                if (readOnlyLayer == null)
                {
                    Console.Error.WriteLine("Layer \"ReadOnly\" not found in the diagram.");
                    return;
                }

                // Store the layer index as a string for comparison with shape membership data
                string readOnlyLayerIndex = readOnlyLayer.IX.ToString();

                // Iterate through all pages and shapes to apply protection where appropriate
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip shapes that are marked as deleted
                        if (shape.Del == BOOL.True)
                            continue;

                        // Ensure the shape has layer membership information
                        if (shape.LayerMem == null || shape.LayerMem.LayerMember == null)
                            continue;

                        string memberValue = shape.LayerMem.LayerMember.Value;
                        if (string.IsNullOrEmpty(memberValue))
                            continue;

                        // Split the semicolon‑separated list of layer indices
                        string[] layerIndices = memberValue.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        bool belongsToReadOnly = false;
                        foreach (string idx in layerIndices)
                        {
                            if (idx.Trim() == readOnlyLayerIndex)
                            {
                                belongsToReadOnly = true;
                                break;
                            }
                        }

                        if (!belongsToReadOnly)
                            continue;

                        // Apply full protection to the shape
                        shape.Protection.LockAspect.Value = BOOL.True;
                        shape.Protection.LockBegin.Value = BOOL.True;
                        shape.Protection.LockCalcWH.Value = BOOL.True;
                        shape.Protection.LockCrop.Value = BOOL.True;
                        shape.Protection.LockCustProp.Value = BOOL.True;
                        shape.Protection.LockDelete.Value = BOOL.True;
                        shape.Protection.LockEnd.Value = BOOL.True;
                        shape.Protection.LockFormat.Value = BOOL.True;
                        shape.Protection.LockFromGroupFormat.Value = BOOL.True;
                        shape.Protection.LockGroup.Value = BOOL.True;
                        shape.Protection.LockHeight.Value = BOOL.True;
                        shape.Protection.LockMoveX.Value = BOOL.True;
                        shape.Protection.LockMoveY.Value = BOOL.True;
                        shape.Protection.LockRotate.Value = BOOL.True;
                        shape.Protection.LockSelect.Value = BOOL.True;
                        shape.Protection.LockTextEdit.Value = BOOL.True;
                        shape.Protection.LockThemeColors.Value = BOOL.True;
                        shape.Protection.LockThemeEffects.Value = BOOL.True;
                        shape.Protection.LockVtxEdit.Value = BOOL.True;
                        shape.Protection.LockWidth.Value = BOOL.True;
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}