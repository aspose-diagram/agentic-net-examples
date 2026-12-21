using System;
using System.IO;
using System.Collections.Generic;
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
                    // Find the 'Design' layer on the current page
                    Layer designLayer = null;
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Design")
                        {
                            designLayer = layer;
                            break;
                        }
                    }

                    // If the Design layer is not present, skip this page
                    if (designLayer == null)
                    {
                        Console.Error.WriteLine("Design layer not found on a page; skipping.");
                        continue;
                    }

                    // Check if a 'Prototype' layer already exists; if not, create it
                    Layer prototypeLayer = null;
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Prototype")
                        {
                            prototypeLayer = layer;
                            break;
                        }
                    }

                    if (prototypeLayer == null)
                    {
                        // Create a new layer named 'Prototype'
                        prototypeLayer = new Layer();
                        prototypeLayer.Name.Value = "Prototype";
                        prototypeLayer.Visible.Value = BOOL.True;
                        prototypeLayer.Print.Value = BOOL.True;
                        prototypeLayer.Lock.Value = BOOL.False;
                        prototypeLayer.IsColorChecked = BOOL.False;

                        // Add the new layer to the page's layer collection
                        page.PageSheet.Layers.Add(prototypeLayer);
                    }

                    // Prepare the layer index strings for comparison
                    string designLayerIndex = designLayer.IX.ToString();
                    string prototypeLayerIndex = prototypeLayer.IX.ToString();

                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Get current layer membership string (may be empty)
                        string memberValue = shape.LayerMem.LayerMember.Value ?? string.Empty;

                        // Split the membership into a list of indices
                        List<string> memberIndices = new List<string>(memberValue.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));

                        // If the shape belongs to the Design layer, ensure it also belongs to Prototype
                        if (memberIndices.Contains(designLayerIndex))
                        {
                            if (!memberIndices.Contains(prototypeLayerIndex))
                            {
                                memberIndices.Add(prototypeLayerIndex);
                                // Update the shape's layer membership
                                shape.LayerMem.LayerMember.Value = string.Join(";", memberIndices);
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
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}