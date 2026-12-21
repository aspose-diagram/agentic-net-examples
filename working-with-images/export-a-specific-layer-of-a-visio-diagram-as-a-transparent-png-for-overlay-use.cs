using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        // Output PNG file (will be created/overwritten)
        string outputPath = "output.png";
        // Name of the layer to export
        string targetLayerName = "OverlayLayer";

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
                    // Iterate through each layer on the current page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        // Show only the target layer; hide all others
                        if (layer.Name.Value == targetLayerName)
                        {
                            layer.Visible.Value = BOOL.True;
                        }
                        else
                        {
                            layer.Visible.Value = BOOL.False;
                        }
                    }
                }

                // Configure PNG export options
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Export only the first page (adjust if needed)
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = 1;

                // Save the diagram as a PNG with only the target layer visible
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Layer \"{targetLayerName}\" exported to PNG successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during export: {ex.Message}");
        }
    }
}