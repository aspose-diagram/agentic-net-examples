using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for preview images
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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate over each page in the diagram
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Retrieve the current page
                Page page = diagram.Pages[i];

                // Get page dimensions
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Add a full‑page watermark text shape
                // Parameters: pinX, pinY, width, height, text, fontName, fontColor, fontSize
                page.AddText(0, 0, pageWidth, pageHeight, "Watermark", "Arial", "#CCCCCC", 36);

                // Configure image export options for a single page
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                imgOptions.PageIndex = i;   // zero‑based page index
                imgOptions.PageCount = 1;   // export only this page

                // Build output file path
                string outputPath = Path.Combine(outputFolder, $"preview_page_{i + 1}.png");

                // Save the page as a PNG image with the watermark applied
                diagram.Save(outputPath, imgOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}