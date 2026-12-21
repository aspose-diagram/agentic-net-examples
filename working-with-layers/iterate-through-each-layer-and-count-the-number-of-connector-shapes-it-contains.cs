using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Iterate through each layer on the current page
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    int connectorCount = 0;

                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape is a connector (1-D shape)
                        if (shape.OneD)
                        {
                            // Get the layer membership string (semicolon-separated indices)
                            string layerMember = shape.LayerMem?.LayerMember?.Value ?? string.Empty;

                            // Split the membership string into individual indices
                            string[] indices = layerMember.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                            // Determine if the shape belongs to the current layer
                            foreach (string idx in indices)
                            {
                                if (idx.Trim() == layer.IX.ToString())
                                {
                                    connectorCount++;
                                    break; // No need to check other indices for this shape
                                }
                            }
                        }
                    }

                    // Output the count for the current layer
                    Console.WriteLine($"Layer '{layer.Name.Value}' (IX={layer.IX}) contains {connectorCount} connector shape(s).");
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}