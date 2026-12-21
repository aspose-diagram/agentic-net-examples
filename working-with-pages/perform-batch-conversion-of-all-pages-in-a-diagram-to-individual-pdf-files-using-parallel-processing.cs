using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input diagram path and output folder.
        string inputPath = "input.vsdx";
        string outputFolder = "output";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect page indices for parallel processing.
                List<int> pageIndices = new List<int>();
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    pageIndices.Add(i);
                }

                // Process each page in parallel.
                Parallel.ForEach(pageIndices, pageIndex =>
                {
                    try
                    {
                        // Retrieve the page (not strictly needed for saving but kept for clarity).
                        Page page = diagram.Pages[pageIndex];

                        // Prepare PDF save options for a single page.
                        PdfSaveOptions pdfOptions = new PdfSaveOptions();
                        pdfOptions.PageIndex = pageIndex; // zero‑based index of the page to export.
                        pdfOptions.PageCount = 1; // export only one page.

                        // Build output file name.
                        string outputPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.pdf");

                        // Save the specific page to PDF.
                        diagram.Save(outputPath, pdfOptions);
                    }
                    catch (Exception ex)
                    {
                        // Log any errors that occur while processing an individual page.
                        Console.Error.WriteLine($"Error processing page {pageIndex + 1}: {ex.Message}");
                    }
                });
            }
        }
        catch (Exception ex)
        {
            // Log errors related to loading the diagram or overall processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}