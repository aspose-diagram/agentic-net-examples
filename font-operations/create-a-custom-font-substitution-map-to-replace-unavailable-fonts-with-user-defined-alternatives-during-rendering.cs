using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Configure custom font substitution map.
            // Replace unavailable fonts with user‑defined alternatives.
            var fontMap = new Dictionary<string, string[]>
            {
                { "MissingFontA", new[] { "Arial" } },
                { "MissingFontB", new[] { "Times New Roman" } }
            };

            // Apply each substitution entry.
            foreach (KeyValuePair<string, string[]> entry in fontMap)
            {
                FontConfigs.SetFontSubstitutes(entry.Key, entry.Value);
            }

            // Set a default fallback font for any other missing fonts.
            FontConfigs.DefaultFontName = "Calibri";

            // Prepare PDF save options with a warning callback to capture font substitution warnings.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.WarningCallback = new FontWarningCallback();

            // Save the diagram to PDF using the configured options.
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}

// Implements IWarningCallback to handle font substitution warnings during rendering.
class FontWarningCallback : IWarningCallback
{
    public void Warning(WarningInfo info)
    {
        // Log only font substitution warnings.
        if (info.WarningType == WarningType.FontSubstitution)
        {
            Console.WriteLine($"Font substitution warning: {info.Description}");
        }
    }
}