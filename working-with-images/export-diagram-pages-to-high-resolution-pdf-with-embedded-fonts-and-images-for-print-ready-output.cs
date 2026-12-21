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
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPdfPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Validate that all fonts used in the diagram are installed on the system
                ValidateFonts(diagram);

                // Configure PDF save options for high‑resolution, print‑ready output
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Use PDF/A compliance to embed fonts
                pdfOptions.Compliance = PdfCompliance.PdfA1b;

                // Set high image quality and resolution
                pdfOptions.JpegQuality = 100;
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;

                // Enable text stream compression
                pdfOptions.TextCompression = PdfTextCompression.Flate;

                // Fallback font if a required font is missing
                pdfOptions.DefaultFont = "Arial";

                // Save the diagram as a PDF using the configured options
                diagram.Save(outputPdfPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF export: {ex.Message}");
        }
    }

    // Checks each font used in the diagram against installed system fonts
    static void ValidateFonts(Diagram diagram)
    {
        try
        {
            // Retrieve installed fonts via Aspose.Drawing.Text
            InstalledFontCollection systemFonts = new InstalledFontCollection();

            // Build a hash set of installed font names for fast lookup
            var installedNames = systemFonts.Families
                                            .Select(f => f.Name)
                                            .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // Iterate over fonts referenced in the diagram
            foreach (Font font in diagram.Fonts)
            {
                string fontName = font.Name ?? string.Empty;
                if (!installedNames.Contains(fontName))
                {
                    Console.WriteLine($"Warning: Font '{fontName}' used in diagram is not installed on the system.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Font validation error: {ex.Message}");
        }
    }
}