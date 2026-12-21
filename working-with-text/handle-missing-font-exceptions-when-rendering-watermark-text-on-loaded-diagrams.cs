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
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Configure global font folder (system fonts) before loading diagram
            string fontFolder = @"C:\Windows\Fonts";
            FontConfigs.SetFontFolder(fontFolder, true);
            // Set a default fallback font
            FontConfigs.DefaultFontName = "Arial";

            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Validate diagram fonts against installed system fonts
            var installedFonts = new InstalledFontCollection();
            var installedNames = installedFonts.Families.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (Font font in diagram.Fonts)
            {
                if (!installedNames.Contains(font.Name))
                {
                    Console.WriteLine($"Warning: Diagram uses missing font \"{font.Name}\".");
                }
            }

            // Add a full‑page watermark to each page
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Center position (pinX, pinY) set to 0 to start at top‑left; watermark will cover whole page
                double pinX = 0;
                double pinY = 0;

                // Font size in inches (e.g., 36 points = 0.5 inches)
                double fontSizeInches = 36.0 / 72.0;

                // Add watermark text
                page.AddText(pinX, pinY, pageWidth, pageHeight,
                    "CONFIDENTIAL", "Arial", "#a5a5a5", fontSizeInches);
            }

            // Prepare PDF save options with warning callback for font substitution
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.WarningCallback = new FontWarningCallback();
            pdfOptions.DefaultFont = "Arial";
            pdfOptions.SaveFormat = SaveFileFormat.Pdf;

            // Save the diagram as PDF
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Implementation of warning callback to capture font substitution warnings
class FontWarningCallback : IWarningCallback
{
    public void Warning(WarningInfo info)
    {
        if (info.WarningType == WarningType.FontSubstitution)
        {
            Console.WriteLine($"Font substitution warning: {info.Description}");
        }
    }
}