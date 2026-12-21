using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (multi‑page diagram)
        string inputPath = "input.vsdx";

        // Output folder where per‑page CSV files will be written
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the source diagram inside a using block
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                int pageCount = sourceDiagram.Pages.Count;

                // Iterate over each page in the source diagram
                for (int i = 0; i < pageCount; i++)
                {
                    try
                    {
                        // Create a new empty diagram for the current page
                        using (Diagram pageDiagram = new Diagram())
                        {
                            // Copy all masters from the source diagram (required for shapes on the page)
                            foreach (Master master in sourceDiagram.Masters)
                            {
                                pageDiagram.Masters.Add(master);
                            }

                            // Retrieve the source page
                            Page srcPage = sourceDiagram.Pages[i];

                            // Add the source page to the new diagram
                            // This adds the page with its shapes, connectors, etc.
                            pageDiagram.Pages.Add(srcPage);

                            // Build output CSV file path (e.g., output/page_1.csv)
                            string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.csv");

                            // Save the single‑page diagram as CSV
                            pageDiagram.Save(outputPath, SaveFileFormat.Csv);
                        }
                    }
                    catch (Exception exPage)
                    {
                        Console.Error.WriteLine($"Error processing page {i + 1}: {exPage.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
        }
    }
}