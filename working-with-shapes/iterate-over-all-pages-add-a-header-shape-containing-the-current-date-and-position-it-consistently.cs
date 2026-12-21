using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define header appearance
                string dateText = DateTime.Now.ToString("d"); // current date
                double headerWidth = 2.0;   // inches
                double headerHeight = 0.5; // inches
                double margin = 0.2;       // inches from top edge

                // Iterate over all pages
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate position: centered horizontally, near top margin
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight - margin - (headerHeight / 2.0);

                    // Add a text shape as the header
                    Shape headerShape = page.AddText(pinX, pinY, headerWidth, headerHeight, dateText);

                    // Optional: set the text alignment to center (horizontal)
                    // Alignment is controlled via the shape's text style; using default alignment here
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