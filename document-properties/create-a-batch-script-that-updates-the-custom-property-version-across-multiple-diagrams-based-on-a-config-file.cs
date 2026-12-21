using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Path to the configuration file (format: diagramPath,Version)
        string configPath = "config.txt";

        // Verify the configuration file exists
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {configPath}");
            return;
        }

        // Read all configuration lines
        string[] lines = File.ReadAllLines(configPath);

        // Process each line in the configuration
        foreach (string line in lines)
        {
            // Skip empty or whitespace-only lines
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Split the line into diagram path and version value
            string[] parts = line.Split(',');
            if (parts.Length < 2)
            {
                Console.Error.WriteLine($"Invalid config line (expected 'path,Version'): {line}");
                continue;
            }

            string inputPath = parts[0].Trim();
            string newVersion = parts[1].Trim();

            // Verify the diagram file exists
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"Input file does not exist: {inputPath}");
                continue;
            }

            // Determine the output file path (original name with "_updated" suffix)
            string directory = Path.GetDirectoryName(inputPath) ?? string.Empty;
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
            string outputPath = Path.Combine(directory, $"{fileNameWithoutExt}_updated.vsdx");

            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(inputPath))
                {
                    // Search for an existing custom property named "Version"
                    CustomProp? versionProp = null;
                    foreach (CustomProp prop in diagram.DocumentProps.CustomProps)
                    {
                        if (prop.Name == "Version")
                        {
                            versionProp = prop;
                            break;
                        }
                    }

                    if (versionProp != null)
                    {
                        // Update the existing property value
                        versionProp.CustomValue.ValueString = newVersion;
                    }
                    else
                    {
                        // Create and add a new custom property
                        CustomProp newProp = new CustomProp();
                        newProp.Name = "Version";
                        newProp.PropType = PropType.String;
                        newProp.CustomValue.ValueString = newVersion;
                        diagram.DocumentProps.CustomProps.Add(newProp);
                    }

                    // Save the updated diagram to the output file
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                Console.WriteLine($"Updated version for '{inputPath}' and saved to '{outputPath}'.");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during processing
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}