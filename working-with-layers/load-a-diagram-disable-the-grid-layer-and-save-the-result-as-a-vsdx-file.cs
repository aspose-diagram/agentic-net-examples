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
                // Iterate through all pages to find the 'Grid' layer
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through layers on the current page
                    for (int layerIndex = 0; layerIndex < page.PageSheet.Layers.Count; layerIndex++)
                    {
                        Layer layer = page.PageSheet.Layers[layerIndex];

                        // Check if the layer name matches 'Grid'
                        if (layer.Name.Value == "Grid")
                        {
                            // Disable the layer by setting its visibility to false
                            layer.Visible.Value = BOOL.False;
                        }
                    }
                }

                // Save the modified diagram as VSDX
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