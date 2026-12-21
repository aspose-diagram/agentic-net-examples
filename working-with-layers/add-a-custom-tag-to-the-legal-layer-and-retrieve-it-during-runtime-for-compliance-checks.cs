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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Assume the first page contains the layers we need
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Find the 'Legal' layer
            Layer legalLayer = null;
            foreach (Layer layer in page.PageSheet.Layers)
            {
                if (layer.Name.Value == "Legal")
                {
                    legalLayer = layer;
                    break;
                }
            }

            // If the 'Legal' layer does not exist, create it
            if (legalLayer == null)
            {
                legalLayer = new Layer();
                legalLayer.Name.Value = "Legal";
                legalLayer.Visible.Value = BOOL.True;
                legalLayer.Print.Value = BOOL.True;
                legalLayer.IsColorChecked = BOOL.False;
                page.PageSheet.Layers.Add(legalLayer);
            }

            // Add a custom tag to the layer using a delimited string in the layer name
            // Format: OriginalName|Tag=Compliance
            string tagKey = "Tag";
            string tagValue = "Compliance";
            string delimiter = "|";

            // Check if the tag already exists
            bool tagExists = false;
            string[] nameParts = legalLayer.Name.Value.Split(new[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string part in nameParts)
            {
                if (part.StartsWith($"{tagKey}="))
                {
                    tagExists = true;
                    break;
                }
            }

            // Append the tag if it's not already present
            if (!tagExists)
            {
                legalLayer.Name.Value = legalLayer.Name.Value + delimiter + $"{tagKey}={tagValue}";
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Retrieve and verify the custom tag at runtime
        try
        {
            // Reload the saved diagram to simulate runtime retrieval
            Diagram loadedDiagram = new Diagram(outputPath);

            if (loadedDiagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Loaded diagram contains no pages.");
                return;
            }

            Page loadedPage = loadedDiagram.Pages[0];
            Layer loadedLegalLayer = null;
            foreach (Layer layer in loadedPage.PageSheet.Layers)
            {
                // The original name part before the delimiter is still "Legal"
                string baseName = layer.Name.Value.Split('|')[0];
                if (baseName == "Legal")
                {
                    loadedLegalLayer = layer;
                    break;
                }
            }

            if (loadedLegalLayer == null)
            {
                Console.Error.WriteLine("Legal layer not found in the loaded diagram.");
                return;
            }

            // Parse the tag from the layer name
            string[] parts = loadedLegalLayer.Name.Value.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
            string retrievedTagValue = null;
            foreach (string part in parts)
            {
                if (part.StartsWith("Tag="))
                {
                    retrievedTagValue = part.Substring("Tag=".Length);
                    break;
                }
            }

            // Output compliance check result
            if (retrievedTagValue == "Compliance")
            {
                Console.WriteLine("Compliance tag found on 'Legal' layer.");
            }
            else
            {
                Console.WriteLine("Compliance tag not found or mismatched on 'Legal' layer.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error retrieving tag: {ex.Message}");
        }
    }
}