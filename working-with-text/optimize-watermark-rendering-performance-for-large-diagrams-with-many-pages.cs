using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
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

        // Load diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Collect pages into a list for parallel processing
                List<Page> pages = new List<Page>();
                foreach (Page p in diagram.Pages)
                {
                    pages.Add(p);
                }

                // Add watermark to each page in parallel
                Parallel.ForEach(pages, page =>
                {
                    // Retrieve page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate center position
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Add full-page watermark text
                    // Font: Calibri, Color: light gray, Size: 0.25 inches
                    page.AddText(pinX, pinY, pageWidth, pageHeight, "CONFIDENTIAL", "Calibri", "#a5a5a5", 0.25);
                });

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
                return;
            }
        }
    }
}