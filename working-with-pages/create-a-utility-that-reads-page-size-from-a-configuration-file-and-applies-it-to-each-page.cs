using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output Visio diagram path
        string outputPath = "output.vsdx";
        // Configuration file containing page size
        string configPath = "pageconfig.txt";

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

        // Default page size values (in inches)
        double pageWidth = 8.5;
        double pageHeight = 11.0;

        // Read and parse configuration file (expected format: width=8.5;height=11)
        try
        {
            string[] lines = File.ReadAllLines(configPath);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] parts = line.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string part in parts)
                {
                    string[] kv = part.Split(new[] { '=' }, 2);
                    if (kv.Length != 2)
                        continue;

                    string key = kv[0].Trim().ToLowerInvariant();
                    string value = kv[1].Trim();

                    if (key == "width" && double.TryParse(value, out double w))
                        pageWidth = w;
                    else if (key == "height" && double.TryParse(value, out double h))
                        pageHeight = h;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load diagram and apply page size to each page
        try
        {
            Diagram diagram = new Diagram(inputPath);

            foreach (Page page in diagram.Pages)
            {
                // Set page width and height (values are in inches)
                page.PageSheet.PageProps.PageWidth.Value = pageWidth;
                page.PageSheet.PageProps.PageHeight.Value = pageHeight;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aspose operation failed: {ex.Message}");
            return;
        }

        Console.WriteLine("Page size applied and diagram saved successfully.");
    }
}