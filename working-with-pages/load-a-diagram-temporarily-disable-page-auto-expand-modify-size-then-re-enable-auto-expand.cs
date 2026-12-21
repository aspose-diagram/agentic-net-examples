using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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
                // Ensure the diagram contains at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Access the first page
                Page page = diagram.Pages[0];

                // Store the original auto‑expand setting
                DrawingResizeTypeValue originalResize = page.PageSheet.PageProps.DrawingResizeType.Value;

                // Temporarily disable page auto‑expand
                page.PageSheet.PageProps.DrawingResizeType.Value = DrawingResizeTypeValue.NotAutomatically;

                // Modify the page size (example: width = 20 inches, height = 15 inches)
                page.PageSheet.PageProps.PageWidth.Value = 20.0;
                page.PageSheet.PageProps.PageHeight.Value = 15.0;

                // Re‑enable page auto‑expand by restoring the original setting
                page.PageSheet.PageProps.DrawingResizeType.Value = originalResize;

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}