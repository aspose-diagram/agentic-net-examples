using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        string configPath = "appsettings.config";

        // Verify input diagram exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify configuration file exists
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Simple configuration manager: reads key=value pairs from a text file
        Dictionary<string, string> config = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in File.ReadAllLines(configPath))
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                continue; // Skip empty lines and comments

            var parts = line.Split(new[] { '=' }, 2);
            if (parts.Length == 2)
                config[parts[0].Trim()] = parts[1].Trim();
        }

        // Retrieve orientation and scaling settings
        string orientationSetting = config.TryGetValue("DefaultOrientation", out var o) ? o : null;
        string scalingSetting = config.TryGetValue("DefaultScaling", out var s) ? s : null;

        // Determine orientation value
        PrintPageOrientationValue orientation = PrintPageOrientationValue.Portrait;
        if (!string.IsNullOrWhiteSpace(orientationSetting) &&
            orientationSetting.Equals("Landscape", StringComparison.OrdinalIgnoreCase))
        {
            orientation = PrintPageOrientationValue.Landscape;
        }

        // Determine scaling factor
        double scaling = 1.0;
        if (!string.IsNullOrWhiteSpace(scalingSetting) &&
            double.TryParse(scalingSetting, out double parsedScaling) && parsedScaling > 0)
        {
            scaling = parsedScaling;
        }

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply orientation and scaling to each page
                foreach (Page page in diagram.Pages)
                {
                    // Set page orientation
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = orientation;

                    // Set scaling factors
                    page.PageSheet.PrintProps.ScaleX.Value = scaling;
                    page.PageSheet.PrintProps.ScaleY.Value = scaling;
                }

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}