using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output folder for individual page files.
        string outputFolder = "output";

        // Verify input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the source diagram.
            Diagram sourceDiagram = new Diagram(inputPath);

            int pageCounter = 0;

            // Process pages one by one. Moving a page to a new diagram removes it from the source,
            // so we loop while pages remain.
            while (sourceDiagram.Pages.Count > 0)
            {
                // Retrieve the first page.
                Page page = sourceDiagram.Pages[0];

                // Resize the page to desired dimensions (e.g., Letter size).
                page.PageSheet.PageProps.PageWidth.Value = 8.5;
                page.PageSheet.PageProps.PageHeight.Value = 11;

                // Create a new diagram to hold this single page.
                Diagram singlePageDiagram = new Diagram();

                // Copy all masters from the source diagram to the new diagram.
                foreach (Master master in sourceDiagram.Masters)
                {
                    singlePageDiagram.Masters.Add(master);
                }

                // Add the page to the new diagram. This moves the page from the source diagram.
                singlePageDiagram.Pages.Add(page);

                // Build the output file name using the page index.
                string outputPath = Path.Combine(outputFolder, $"page_{pageCounter}.vsdx");

                // Save the single-page diagram.
                singlePageDiagram.Save(outputPath, SaveFileFormat.Vsdx);

                Console.WriteLine($"Exported page {pageCounter} to {outputPath}");

                pageCounter++;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}