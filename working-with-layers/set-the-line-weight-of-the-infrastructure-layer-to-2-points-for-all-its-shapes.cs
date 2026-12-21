using System;
using System.IO;
using System.Linq;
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
                // Find the layer named "Infrastructure" in the first page's sheet
                Layer? targetLayer = null;
                // Layers are stored in each page's PageSheet.Layers collection
                // Assuming the layer exists on the first page (layers are document-wide)
                if (diagram.Pages.Count > 0)
                {
                    foreach (Layer layer in diagram.Pages[0].PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Infrastructure")
                        {
                            targetLayer = layer;
                            break;
                        }
                    }
                }

                if (targetLayer == null)
                {
                    Console.Error.WriteLine("Layer 'Infrastructure' not found.");
                    return;
                }

                // Convert 2 points to inches (1 point = 1/72 inch)
                double lineWeightInches = 2.0 / 72.0;

                // Get the string representation of the target layer index
                string targetLayerIndex = targetLayer.IX.ToString();

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get the layer membership string (semicolon-separated indices)
                        string layerMember = shape.LayerMem.LayerMember.Value;
                        if (string.IsNullOrEmpty(layerMember))
                            continue;

                        // Split the membership string and check for the target layer index
                        string[] memberIndices = layerMember
                            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                        if (memberIndices.Contains(targetLayerIndex))
                        {
                            // Set the line weight for the shape (in inches)
                            shape.Line.LineWeight.Value = lineWeightInches;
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