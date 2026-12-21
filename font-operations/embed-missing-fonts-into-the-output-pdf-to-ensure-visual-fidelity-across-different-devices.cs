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
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output PDF file path
        string outputPath = "output.pdf";
        // Optional custom font folder
        string fontFolder = "fonts";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Configure load options with custom font folder (recursive scan)
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.FontConfigs.SetFontFolder(fontFolder, true);

            // Load the diagram with the specified load options
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Validate that all fonts used in the diagram are installed on the system
            InstalledFontCollection installedFonts = new InstalledFontCollection();
            foreach (Font font in diagram.Fonts)
            {
                bool isInstalled = installedFonts.Families.Any(f => f.Name.Equals(font.Name, StringComparison.OrdinalIgnoreCase));
                if (!isInstalled)
                {
                    Console.WriteLine($"Missing system font: {font.Name}");
                }
            }

            // Set up PDF save options
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            // Specify a fallback default font
            pdfOptions.DefaultFont = "Arial";
            // Assign warning callback to capture font substitution warnings
            pdfOptions.WarningCallback = new FontWarningCallback();

            // Save the diagram to PDF with the configured options
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Implementation of warning callback to handle font substitution warnings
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