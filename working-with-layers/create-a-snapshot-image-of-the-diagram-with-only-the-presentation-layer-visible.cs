using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output snapshot image (PNG)
        string outputPath = "output.png";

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
                    // Hide all layers on the current page
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        layer.Visible.Value = BOOL.False;
                    }

                    // Find the 'Presentation' layer and make it visible
                    foreach (Layer layer in page.PageSheet.Layers)
                    {
                        if (layer.Name.Value == "Presentation")
                        {
                            layer.Visible.Value = BOOL.True;
                            break;
                        }
                    }
                }

                // Configure image save options for PNG format
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Export the first page as a snapshot (adjust PageIndex if needed)
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = 1;

                // Save the diagram snapshot as an image
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}