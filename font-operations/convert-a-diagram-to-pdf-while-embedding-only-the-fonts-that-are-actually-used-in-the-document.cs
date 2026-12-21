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
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the collection of fonts installed on the system
                InstalledFontCollection installedFonts = new InstalledFontCollection();

                // Iterate over fonts used in the diagram and warn if any are missing on the system
                foreach (Font font in diagram.Fonts)
                {
                    bool isInstalled = installedFonts.Families.Any(f =>
                        string.Equals(f.Name, font.Name, StringComparison.OrdinalIgnoreCase));

                    if (!isInstalled)
                    {
                        Console.Error.WriteLine($"Warning: Font '{font.Name}' used in diagram is not installed on the system.");
                    }
                }

                // Configure PDF save options; Aspose.Diagram embeds only the fonts actually used
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Optionally set a fallback font if needed
                // pdfOptions.DefaultFont = "Arial";

                // Save the diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}