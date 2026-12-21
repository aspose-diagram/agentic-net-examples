using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // JSON metadata file path
        string jsonPath = "metadata.json";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify JSON metadata file exists
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Metadata file does not exist: {jsonPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read and parse the JSON metadata
                string jsonContent = File.ReadAllText(jsonPath);
                using JsonDocument doc = JsonDocument.Parse(jsonContent);
                JsonElement root = doc.RootElement;

                // Extract the "title" property from JSON; fallback to empty string if missing
                string pageTitle = root.TryGetProperty("title", out JsonElement titleElement) && titleElement.ValueKind == JsonValueKind.String
                    ? titleElement.GetString() ?? string.Empty
                    : string.Empty;

                // Update the name of each page in the diagram (page title equivalent)
                foreach (Page page in diagram.Pages)
                {
                    // Set the page name to the title from JSON
                    page.Name = pageTitle;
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