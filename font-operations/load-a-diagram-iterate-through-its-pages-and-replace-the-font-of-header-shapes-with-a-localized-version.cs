using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the localized font name to apply to header/footer text
                string localizedFont = "Noto Sans";

                // Update the global header/footer font settings
                var headerFooterFont = diagram.HeaderFooter.HeaderFooterFont;
                headerFooterFont.FaceName = localizedFont;   // Set font face name
                headerFooterFont.Height = -16;               // Example size (negative value per API)
                headerFooterFont.Weight = 400;               // Normal weight

                // Optionally, update header/footer text if needed (example placeholders)
                diagram.HeaderFooter.HeaderLeft = "Localized Header Left";
                diagram.HeaderFooter.HeaderCenter = "Localized Header Center";
                diagram.HeaderFooter.HeaderRight = "Localized Header Right";

                // Iterate through all pages (if additional per-page header shape handling is required)
                foreach (Page page in diagram.Pages)
                {
                    // No specific per-page header shape logic required for this task
                    // The global HeaderFooter settings apply to all pages
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}