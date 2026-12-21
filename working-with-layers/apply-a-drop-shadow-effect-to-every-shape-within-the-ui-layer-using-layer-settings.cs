using System;
using System.IO;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Locate the layer named "UI" on the current page
                    Layer uiLayer = null;
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name != null && layer.Name.Value == "UI")
                        {
                            uiLayer = layer;
                            break;
                        }
                    }

                    // If the UI layer is not present on this page, skip processing
                    if (uiLayer == null)
                        continue;

                    // Process each shape on the page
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

                        // Determine if the shape belongs to the UI layer
                        var layerIndices = memberValue
                            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(s => s.Trim());

                        if (!layerIndices.Contains(uiLayer.IX.ToString()))
                            continue;

                        // Apply a simple drop shadow to the shape
                        shape.Fill.ShapeShdwType.Value = ShapeShdwTypeValue.Simple;   // Enable simple shadow
                        shape.Fill.ShdwForegnd.Value = "#000000";                    // Shadow color: black
                        shape.Fill.ShdwForegndTrans.Value = 0.3;                     // 30% transparency
                        shape.Fill.ShapeShdwOffsetX.Value = 0.05;                    // Horizontal offset
                        shape.Fill.ShapeShdwOffsetY.Value = 0.05;                    // Vertical offset
                    }
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}