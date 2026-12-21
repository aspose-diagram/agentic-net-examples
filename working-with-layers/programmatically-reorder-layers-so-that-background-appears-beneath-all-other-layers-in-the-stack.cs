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
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Access the layer collection via PageSheet
                    LayerCollection layers = page.PageSheet.Layers;

                    // Find the layer named "Background"
                    Layer backgroundLayer = null;
                    foreach (Layer layer in layers)
                    {
                        if (layer.Name.Value == "Background")
                        {
                            backgroundLayer = layer;
                            break;
                        }
                    }

                    if (backgroundLayer != null)
                    {
                        // Create a new layer copying properties from the original background layer
                        Layer newLayer = new Layer();
                        newLayer.Name.Value = backgroundLayer.Name.Value;
                        newLayer.Visible.Value = backgroundLayer.Visible.Value;
                        newLayer.Print.Value = backgroundLayer.Print.Value;
                        newLayer.Lock.Value = backgroundLayer.Lock.Value;
                        newLayer.IsColorChecked = backgroundLayer.IsColorChecked;
                        newLayer.Color.Value = backgroundLayer.Color.Value;

                        // Add the new layer to the collection
                        layers.Add(newLayer);

                        // Attempt to set the new layer as the first (bottom) layer
                        try
                        {
                            newLayer.IX = 0;
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Failed to set layer index: {ex.Message}");
                        }

                        // Hide the original background layer
                        backgroundLayer.Visible.Value = BOOL.False;
                    }

                    // Ensure every shape has a solid fill pattern
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Del == BOOL.True)
                            continue;

                        // Set fill pattern to solid (value 1)
                        shape.Fill.FillPattern.Value = 1;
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
