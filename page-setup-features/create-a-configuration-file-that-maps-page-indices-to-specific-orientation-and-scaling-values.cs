using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output configuration file path
        string outputPath = "pageConfig.json";

        // Prepare a list of configuration entries mapping page indices to orientation and scaling
        var configEntries = new List<PageConfig>();

        // Example mapping for page 0: Landscape orientation, 100% scaling
        configEntries.Add(new PageConfig
        {
            PageIndex = 0,
            Orientation = PrintPageOrientationValue.Landscape.ToString(),
            ScaleX = 1.0,
            ScaleY = 1.0
        });

        // Example mapping for page 1: Portrait orientation, 80% scaling
        configEntries.Add(new PageConfig
        {
            PageIndex = 1,
            Orientation = PrintPageOrientationValue.Portrait.ToString(),
            ScaleX = 0.8,
            ScaleY = 0.8
        });

        // Example mapping for page 2: Landscape orientation, 120% scaling
        configEntries.Add(new PageConfig
        {
            PageIndex = 2,
            Orientation = PrintPageOrientationValue.Landscape.ToString(),
            ScaleX = 1.2,
            ScaleY = 1.2
        });

        try
        {
            // Serialize the configuration to JSON with indentation for readability
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(configEntries, jsonOptions);

            // Write the JSON content to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Configuration file created successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any errors that occur during file writing
            Console.Error.WriteLine($"Error creating configuration file: {ex.Message}");
        }
    }

    // Helper class representing a single page configuration entry
    private class PageConfig
    {
        public int PageIndex { get; set; }
        public string Orientation { get; set; }
        public double ScaleX { get; set; }
        public double ScaleY { get; set; }
    }
}