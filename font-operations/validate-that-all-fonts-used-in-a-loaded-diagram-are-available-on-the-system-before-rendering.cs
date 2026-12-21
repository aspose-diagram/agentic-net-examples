using System;
using System.IO;
using System.Collections.Generic;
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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve installed system fonts using Aspose.Drawing.Text
                InstalledFontCollection installedFontCollection = new InstalledFontCollection();

                // Build a hash set of installed font names for fast lookup (case‑insensitive)
                HashSet<string> installedFontNames = new HashSet<string>(
                    installedFontCollection.Families.Select(f => f.Name),
                    StringComparer.OrdinalIgnoreCase);

                // Collect fonts used in the diagram that are missing on the system
                List<string> missingFonts = new List<string>();

                foreach (Font diagramFont in diagram.Fonts)
                {
                    // Some Font objects may have empty or null names; skip those
                    if (string.IsNullOrEmpty(diagramFont.Name))
                        continue;

                    if (!installedFontNames.Contains(diagramFont.Name))
                        missingFonts.Add(diagramFont.Name);
                }

                // If any fonts are missing, report and abort rendering
                if (missingFonts.Count > 0)
                {
                    Console.Error.WriteLine("The following fonts used in the diagram are not installed on the system:");
                    foreach (string fontName in missingFonts)
                    {
                        Console.Error.WriteLine($"- {fontName}");
                    }
                    Console.Error.WriteLine("Rendering aborted due to missing fonts.");
                    return;
                }

                // All fonts are available – proceed to render the diagram to PDF
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.SaveFormat = SaveFileFormat.Pdf; // Explicitly set format
                // Optionally set a fallback default font
                // pdfOptions.DefaultFont = "Arial";

                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram rendered successfully to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}