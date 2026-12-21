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
            // Load the source Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Flag to indicate whether the Draft layer was found
                bool draftLayerFound = false;
                // Store references to the Draft and Final layers
                Layer draftLayer = null;
                Layer finalLayer = null;

                // Iterate through pages to locate the Draft layer (layers are stored in each page's PageSheet)
                foreach (Page page in diagram.Pages)
                {
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Draft")
                        {
                            draftLayer = layer;
                            draftLayerFound = true;
                            // Clone the Draft layer properties into a new layer named "Final"
                            finalLayer = new Layer();
                            finalLayer.Name.Value = "Final";
                            finalLayer.Visible.Value = draftLayer.Visible.Value;
                            finalLayer.Print.Value = draftLayer.Print.Value;
                            finalLayer.Lock.Value = draftLayer.Lock.Value;
                            finalLayer.IsColorChecked = draftLayer.IsColorChecked;
                            finalLayer.Color.Value = draftLayer.Color.Value;

                            // Add the new layer to the same page's layer collection
                            page.PageSheet.Layers.Add(finalLayer);
                            // No need to continue searching after the first match
                            break;
                        }
                    }
                    if (draftLayerFound) break;
                }

                if (!draftLayerFound || draftLayer == null || finalLayer == null)
                {
                    Console.Error.WriteLine("Layer 'Draft' not found in the diagram.");
                    return;
                }

                // Retrieve the indices of the original and cloned layers
                int draftIndex = draftLayer.IX;
                int finalIndex = finalLayer.IX;

                // Update shape layer memberships: add the new layer to shapes that belong to Draft
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Get current layer membership string (semicolon-separated)
                        string memberString = shape.LayerMem.LayerMember.Value;
                        var members = memberString
                            .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                            .Select(p => p.Trim())
                            .ToList();

                        // If shape belongs to Draft layer, add Final layer index
                        if (members.Contains(draftIndex.ToString()))
                        {
                            if (!members.Contains(finalIndex.ToString()))
                            {
                                members.Add(finalIndex.ToString());
                                shape.LayerMem.LayerMember.Value = string.Join(";", members);
                            }
                        }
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