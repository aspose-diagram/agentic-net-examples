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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether the target layer was found
            bool layerFound = false;

            // Iterate through all pages and their layers
            foreach (Page page in diagram.Pages)
            {
                foreach (Layer layer in page.PageSheet.Layers)
                {
                    // Compare layer name using the .Value property
                    if (layer.Name.Value == "Security")
                    {
                        // Append custom metadata to the layer name using a delimiter
                        // Example format: "Security|Meta=Processed"
                        string originalName = layer.Name.Value;
                        string metadata = "Meta=Processed";
                        layer.Name.Value = $"{originalName}|{metadata}";
                        layerFound = true;
                        // No need to continue searching after the first match
                        break;
                    }
                }

                if (layerFound)
                    break;
            }

            if (!layerFound)
            {
                Console.Error.WriteLine("Layer named 'Security' was not found in the diagram.");
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}