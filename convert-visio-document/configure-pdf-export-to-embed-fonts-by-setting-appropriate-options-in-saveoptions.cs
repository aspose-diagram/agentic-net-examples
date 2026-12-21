using System;
using System.IO;
using System.Linq;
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
        string fontFolder = "fonts";

        // Verify that the input diagram file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify that the font folder exists.
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Configure Aspose.Diagram to use custom font folder.
            // FontConfigs.SetFontFolder requires the folder path and a recursive flag.
            FontConfigs.SetFontFolder(fontFolder, true);

            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Optional: Validate that all fonts used in the diagram are installed.
            // Enumerate installed system fonts using Aspose.Drawing.Text.
            var installedFonts = new InstalledFontCollection().Families
                .Select(f => f.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (Font font in diagram.Fonts)
            {
                if (!installedFonts.Contains(font.Name))
                {
                    Console.WriteLine($"Warning: Font \"{font.Name}\" used in diagram is not installed on the system.");
                }
            }

            // Set up PDF save options.
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Set a fallback font in case a required font is missing.
            pdfOptions.DefaultFont = "Arial";

            // Set PDF/A compliance (optional but commonly used for font embedding scenarios).
            pdfOptions.Compliance = PdfCompliance.PdfA1b;

            // Increase resolution for raster images embedded in the PDF.
            pdfOptions.HorizontalResolution = 300;
            pdfOptions.VerticalResolution = 300;
            pdfOptions.JpegQuality = 100;

            // Assign a warning callback to capture font substitution warnings.
            pdfOptions.WarningCallback = new FontWarningCallback();

            // Save the diagram as PDF using the configured options.
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }

    // Implementation of IWarningCallback to handle font substitution warnings.
    private class FontWarningCallback : IWarningCallback
    {
        public void Warning(WarningInfo info)
        {
            if (info.WarningType == WarningType.FontSubstitution)
            {
                Console.WriteLine($"Font substitution warning: {info.Description}");
            }
        }
    }
}