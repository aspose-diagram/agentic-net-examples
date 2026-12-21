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
        // JSON file containing AutoSpaceOptions settings
        string jsonPath = "autoSpaceSettings.json";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify JSON settings file exists
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Settings file does not exist: {jsonPath}");
            return;
        }

        // Define a class to match the JSON structure
        // Expected JSON: { "DistanceInHorizontal": 2, "DistanceInVertical": 2 }
        AutoSpaceSettings? settings = null;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            settings = JsonSerializer.Deserialize<AutoSpaceSettings>(jsonContent);
            if (settings == null)
            {
                Console.Error.WriteLine("Failed to deserialize AutoSpace settings.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading JSON settings: {ex.Message}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Create AutoSpaceOptions and apply settings from JSON
            AutoSpaceOptions options = new AutoSpaceOptions();
            options.DistanceInHorizontal = settings.DistanceInHorizontal;
            options.DistanceInVertical = settings.DistanceInVertical;

            // Apply auto-spacing to each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Auto-space all shapes on the current page using the configured options
                page.AutoSpaceShapes(page.Shapes, options);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aspose operation failed: {ex.Message}");
        }
    }

    // Helper class matching the JSON structure for auto-space settings
    private class AutoSpaceSettings
    {
        public double DistanceInHorizontal { get; set; }
        public double DistanceInVertical { get; set; }
    }
}