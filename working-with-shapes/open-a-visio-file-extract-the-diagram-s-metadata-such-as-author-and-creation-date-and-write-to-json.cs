using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string outputPath = "metadata.json";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Extract built‑in document properties
                string author = diagram.DocumentProps.Creator;
                DateTime created = diagram.DocumentProps.TimeCreated;
                DateTime lastSaved = diagram.DocumentProps.TimeSaved;

                // Create an anonymous object to hold the metadata
                var metadata = new
                {
                    Author = author,
                    Created = created,
                    LastSaved = lastSaved
                };

                // Serialize the metadata to indented JSON
                string json = JsonSerializer.Serialize(metadata, new JsonSerializerOptions { WriteIndented = true });

                // Write the JSON string to the output file
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"Error processing Visio file: {ex.Message}");
        }
    }
}