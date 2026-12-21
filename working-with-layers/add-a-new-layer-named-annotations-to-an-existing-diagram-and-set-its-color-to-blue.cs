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
            // Load the existing diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Create a new layer named "Annotations"
                    Layer layer = new Layer();
                    layer.Name.Value = "Annotations";
                    layer.Visible.Value = BOOL.True;
                    layer.IsColorChecked = BOOL.True;
                    // Set layer color to blue (hex code)
                    layer.Color.Value = "#0000FF";

                    // Add the new layer to the page's layer collection
                    page.PageSheet.Layers.Add(layer);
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