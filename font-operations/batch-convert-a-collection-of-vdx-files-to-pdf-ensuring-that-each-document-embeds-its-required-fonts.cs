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
        // Define input and output folders
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify that the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Configure global font settings before loading any diagrams
        try
        {
            // Set the system fonts folder as a font source (recursive scan)
            string systemFontDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            FontConfigs.SetFontFolder(systemFontDir, true);

            // Set a fallback default font name
            FontConfigs.DefaultFontName = "Arial";
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error configuring font settings: {ex.Message}");
            return;
        }

        // Retrieve all VDX files from the input folder
        string[] vdxFiles = Directory.GetFiles(inputFolder, "*.vdx");

        // Process each VDX file
        foreach (string vdxPath in vdxFiles)
        {
            // Determine the corresponding PDF output path
            string outputPdfPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(vdxPath) + ".pdf");

            try
            {
                // Load the diagram inside a using block
                using (Diagram diagram = new Diagram(vdxPath))
                {
                    // Enumerate installed system fonts
                    var installedFonts = new InstalledFontCollection();
                    var installedFontNames = installedFonts.Families
                        .Select(f => f.Name)
                        .ToHashSet(StringComparer.OrdinalIgnoreCase);

                    // Log any fonts required by the diagram that are missing on the system
                    foreach (Font font in diagram.Fonts)
                    {
                        if (!installedFontNames.Contains(font.Name))
                        {
                            Console.Error.WriteLine($"Warning: Font \"{font.Name}\" required by \"{vdxPath}\" is not installed.");
                        }
                    }

                    // Configure PDF save options
                    PdfSaveOptions pdfOptions = new PdfSaveOptions();
                    pdfOptions.DefaultFont = "Arial";

                    // Save the diagram as PDF
                    diagram.Save(outputPdfPath, pdfOptions);
                }

                Console.WriteLine($"Converted \"{vdxPath}\" to \"{outputPdfPath}\".");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during conversion
                Console.Error.WriteLine($"Error converting \"{vdxPath}\": {ex.Message}");
            }
        }
    }
}