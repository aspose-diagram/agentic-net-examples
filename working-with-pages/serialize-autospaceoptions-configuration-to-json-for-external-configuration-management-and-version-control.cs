using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file and output JSON configuration file.
        string inputPath = "input.vsdx";
        string outputPath = "output.json";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Create and configure AutoSpaceOptions.
            AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
            autoSpaceOptions.DistanceInHorizontal = 2; // Horizontal spacing.
            autoSpaceOptions.DistanceInVertical = 2;   // Vertical spacing.

            // (Optional) Apply auto-spacing to the first page's shapes.
            if (diagram.Pages.Count > 0)
            {
                Page firstPage = diagram.Pages[0];
                firstPage.AutoSpaceShapes(firstPage.Shapes, autoSpaceOptions);
            }

            // Serialize the AutoSpaceOptions configuration to JSON.
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(autoSpaceOptions, jsonOptions);

            // Write the JSON to the output file.
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}