using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output DOT graph file
        string outputPath = "output.dot";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // StringBuilder for DOT content
            StringBuilder dotBuilder = new StringBuilder();
            dotBuilder.AppendLine("digraph G {");
            dotBuilder.AppendLine("    rankdir=LR;");

            // Iterate through each page
            foreach (Page page in diagram.Pages)
            {
                // Process layers on the current page
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    // Create a node for the layer
                    string layerId = $"layer_{layer.IX}";
                    string layerLabel = layer.Name?.Value?.Replace("\"", "\\\"") ?? $"Layer_{layer.IX}";
                    dotBuilder.AppendLine($"    {layerId} [shape=box, style=filled, color=lightgrey, label=\"{layerLabel}\"];");
                }

                // Process shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Create a node for the shape using its ID
                    string shapeId = $"shape_{shape.ID}";
                    // Use shape's NameU if available, otherwise fallback to text or ID
                    string shapeLabel = shape.NameU ?? "";
                    if (string.IsNullOrWhiteSpace(shapeLabel))
                    {
                        // Attempt to get visible text
                        shapeLabel = shape.Text?.Value?.Text ?? "";
                    }
                    if (string.IsNullOrWhiteSpace(shapeLabel))
                    {
                        shapeLabel = $"Shape_{shape.ID}";
                    }
                    shapeLabel = shapeLabel.Replace("\"", "\\\"");
                    dotBuilder.AppendLine($"    {shapeId} [shape=ellipse, label=\"{shapeLabel}\"];");

                    // Determine layer memberships
                    string layerMember = shape.LayerMem?.LayerMember?.Value ?? "";
                    if (!string.IsNullOrEmpty(layerMember))
                    {
                        string[] indices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string idxStr in indices)
                        {
                            if (int.TryParse(idxStr.Trim(), out int layerIndex))
                            {
                                // Find the layer with matching IX
                                foreach (Layer layer in page.PageSheet.Layers)
                                {
                                    if (layer.IX == layerIndex)
                                    {
                                        string layerId = $"layer_{layer.IX}";
                                        // Create an edge from layer to shape
                                        dotBuilder.AppendLine($"    {layerId} -> {shapeId};");
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            dotBuilder.AppendLine("}");

            // Write DOT content to output file
            File.WriteAllText(outputPath, dotBuilder.ToString());
            Console.WriteLine($"DOT graph generated successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}