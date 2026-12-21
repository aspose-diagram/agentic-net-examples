using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define file paths.
        string configPath = "config.txt";
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify configuration file exists.
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {configPath}");
            return;
        }

        // Verify input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Default watermark settings.
        string watermarkText = "Sample Watermark";
        double opacity = 1.0; // Fully opaque by default.

        // Read and parse configuration file (simple key=value format).
        try
        {
            foreach (var line in File.ReadAllLines(configPath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue; // Skip empty lines and comments.

                var parts = line.Split(new[] { '=' }, 2);
                if (parts.Length != 2)
                    continue; // Invalid line, ignore.

                var key = parts[0].Trim();
                var value = parts[1].Trim();

                if (key.Equals("Text", StringComparison.OrdinalIgnoreCase))
                {
                    watermarkText = value;
                }
                else if (key.Equals("Opacity", StringComparison.OrdinalIgnoreCase))
                {
                    if (double.TryParse(value, out double parsedOpacity))
                    {
                        // Clamp opacity between 0 and 1.
                        opacity = Math.Max(0.0, Math.Min(1.0, parsedOpacity));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the Visio diagram.
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Add watermark to each page.
        try
        {
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions.
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Center position for the watermark.
                double pinX = pageWidth / 2.0;
                double pinY = pageHeight / 2.0;

                // Add full‑page text shape as watermark.
                Shape watermarkShape = page.AddText(pinX, pinY, pageWidth, pageHeight,
                                                   watermarkText, "Calibri", "#A5A5A5", 0.25);

                // Set fill transparency based on opacity (transparency = 1 - opacity).
                watermarkShape.Fill.FillForegndTrans.Value = 1.0 - opacity;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error applying watermark: {ex.Message}");
            return;
        }

        // Save the modified diagram.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }
}