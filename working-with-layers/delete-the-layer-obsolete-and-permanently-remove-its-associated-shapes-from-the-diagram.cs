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
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Find the layer named "Obsolete" in the current page's layer collection
                    Aspose.Diagram.Layer obsoleteLayer = null;
                    foreach (Aspose.Diagram.Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Obsolete")
                        {
                            obsoleteLayer = layer;
                            break;
                        }
                    }

                    // If the layer does not exist on this page, continue to next page
                    if (obsoleteLayer == null)
                        continue;

                    // Store the layer index as string for comparison with shape memberships
                    string obsoleteLayerIndex = obsoleteLayer.IX.ToString();

                    // Collect shapes that belong to the obsolete layer
                    List<Aspose.Diagram.Shape> shapesToRemove = new List<Aspose.Diagram.Shape>();
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        string layerMember = shape.LayerMem.LayerMember.Value;
                        if (string.IsNullOrEmpty(layerMember))
                            continue;

                        // Split the semicolon‑separated list of layer indices
                        string[] memberIndices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string idx in memberIndices)
                        {
                            if (idx.Trim() == obsoleteLayerIndex)
                            {
                                shapesToRemove.Add(shape);
                                break;
                            }
                        }
                    }

                    // Remove the collected shapes from the page
                    foreach (Aspose.Diagram.Shape shape in shapesToRemove)
                    {
                        page.Shapes.Remove(shape);
                    }

                    // Hide the obsolete layer (cannot be removed from collection)
                    obsoleteLayer.Visible.Value = BOOL.False;
                    obsoleteLayer.Print.Value = BOOL.False;
                }

                // Save the modified diagram to the output file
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