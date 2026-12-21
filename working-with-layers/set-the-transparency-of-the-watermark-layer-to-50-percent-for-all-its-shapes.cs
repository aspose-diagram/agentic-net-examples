using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
                // Find the 'Watermark' layer on the first page to obtain its index (IX)
                int watermarkLayerIx = -1;
                if (diagram.Pages.Count > 0)
                {
                    Page firstPage = diagram.Pages[0];
                    foreach (Layer layer in firstPage.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Watermark")
                        {
                            watermarkLayerIx = layer.IX;
                            break;
                        }
                    }
                }

                // If the layer was not found, report and exit
                if (watermarkLayerIx == -1)
                {
                    Console.Error.WriteLine("Layer named 'Watermark' was not found in the diagram.");
                    return;
                }

                // Prepare the layer index string for comparison
                string targetLayerIndexStr = watermarkLayerIx.ToString();

                // Iterate over all pages and their shapes
                foreach (Page page in diagram.Pages)
                {
                    for (int i = 0; i < page.Shapes.Count; i++)
                    {
                        Shape shape = page.Shapes[i];

                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Retrieve the layer membership string (semicolon‑separated)
                        string membership = shape.LayerMem.LayerMember.Value;
                        if (string.IsNullOrEmpty(membership))
                            continue;

                        // Check if the shape belongs to the 'Watermark' layer
                        string[] members = membership.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        bool belongsToWatermark = false;
                        foreach (string m in members)
                        {
                            if (m.Trim() == targetLayerIndexStr)
                            {
                                belongsToWatermark = true;
                                break;
                            }
                        }

                        if (!belongsToWatermark)
                            continue;

                        // Set fill foreground and background transparency to 50% (0.5)
                        shape.Fill.FillForegndTrans.Value = 0.5;
                        shape.Fill.FillBkgndTrans.Value = 0.5;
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