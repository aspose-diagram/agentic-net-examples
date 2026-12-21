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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Find the index of the "Marketing" layer on this page
                    int marketingLayerIndex = -1;
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Marketing")
                        {
                            marketingLayerIndex = layer.IX;
                            break;
                        }
                    }

                    // If the layer is not present on this page, skip to next page
                    if (marketingLayerIndex == -1)
                        continue;

                    // Process each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get the shape's layer membership string
                        string layerMember = shape.LayerMem.LayerMember.Value ?? string.Empty;

                        // Split the membership list and check for the target layer index
                        string[] members = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        bool belongsToMarketing = false;
                        foreach (string member in members)
                        {
                            if (member.Trim() == marketingLayerIndex.ToString())
                            {
                                belongsToMarketing = true;
                                break;
                            }
                        }

                        // If the shape belongs to the "Marketing" layer, change its fill color
                        if (belongsToMarketing)
                        {
                            // Set solid fill pattern
                            shape.Fill.FillPattern.Value = 1;
                            // Set light gray fill foreground color
                            shape.Fill.FillForegnd.Value = "#D3D3D3";
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}