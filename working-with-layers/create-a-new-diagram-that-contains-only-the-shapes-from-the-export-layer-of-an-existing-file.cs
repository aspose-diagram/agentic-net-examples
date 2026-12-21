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

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Create a new empty diagram (contains a default page)
                using (Diagram targetDiagram = new Diagram())
                {
                    // Copy all masters from source to target to preserve shape definitions
                    foreach (Master srcMaster in sourceDiagram.Masters)
                    {
                        targetDiagram.Masters.Add(srcMaster);
                    }

                    // Locate the layer named "Export" (searching the first page's layers)
                    Layer exportLayer = null;
                    foreach (Layer layer in sourceDiagram.Pages[0].PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Export")
                        {
                            exportLayer = layer;
                            break;
                        }
                    }

                    if (exportLayer == null)
                    {
                        Console.Error.WriteLine("Layer named 'Export' was not found in the source diagram.");
                        return;
                    }

                    // Reference to the target page (the default page)
                    Page targetPage = targetDiagram.Pages[0];

                    // Iterate through each page of the source diagram
                    foreach (Page srcPage in sourceDiagram.Pages)
                    {
                        // Iterate through each shape on the source page
                        foreach (Shape srcShape in srcPage.Shapes)
                        {
                            // Retrieve the layer membership string (semicolon‑separated indices)
                            string membership = srcShape.LayerMem.LayerMember.Value;
                            if (string.IsNullOrEmpty(membership))
                                continue;

                            // Split the membership string and check for the Export layer index
                            string[] indices = membership.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string idx in indices)
                            {
                                if (idx.Trim() == exportLayer.IX.ToString())
                                {
                                    // Shape belongs to the Export layer – copy it to the target page
                                    // Add the shape object to the target page's shape collection
                                    targetPage.Shapes.Add(srcShape);
                                    break;
                                }
                            }
                        }
                    }

                    // Save the new diagram containing only Export‑layer shapes
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}