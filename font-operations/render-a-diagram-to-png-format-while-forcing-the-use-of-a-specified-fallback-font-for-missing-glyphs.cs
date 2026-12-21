using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PNG file path
        string outputPath = "output.png";
        // Fallback font to use when a glyph is missing
        string fallbackFont = "Arial";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Set the global default font for the Aspose.Diagram rendering engine
        try
        {
            FontConfigs.DefaultFontName = fallbackFont;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error setting default font: {ex.Message}");
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Configure PNG export options
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                // Force the fallback font for missing glyphs
                saveOptions.DefaultFont = fallbackFont;
                // Assign a warning callback to capture font substitution warnings
                saveOptions.WarningCallback = new FontWarningLogger();

                // Export the diagram to PNG using the configured options
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
        }
    }

    // Implementation of IWarningCallback to log warnings (e.g., font substitution)
    private class FontWarningLogger : IWarningCallback
    {
        public void Warning(WarningInfo info)
        {
            // Log warning type and description
            Console.Error.WriteLine($"Warning ({info.WarningType}): {info.Description}");
        }
    }
}