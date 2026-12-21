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
                // Iterate through all pages to find the 'Architecture' layer
                foreach (Page page in diagram.Pages)
                {
                    // Ensure the page has a PageSheet (safety check)
                    if (page.PageSheet == null) continue;

                    // Search for the layer by name
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name != null && layer.Name.Value == "Architecture")
                        {
                            // Lock the layer to prevent edits
                            layer.Lock.Value = BOOL.True;

                            // Optionally, also hide the layer from the UI (not required)
                            // layer.Visible.Value = BOOL.False;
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