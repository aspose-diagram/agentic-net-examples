using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after adding watermark
        string outputPath = "output.vsdx";
        // Maximum allowed increase in file size (bytes)
        long sizeLimit = 500000; // 500 KB

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Assume we work with the first page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("Diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Retrieve page dimensions (in inches)
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Define watermark properties
            string watermarkText = "Watermark";
            string fontName = "Calibri";
            string fontColor = "#a5a5a5";
            // Font size in points converted to inches (e.g., 36pt -> 0.5 inches)
            double fontSizeInches = 36.0 / 72.0;

            // Add watermark covering the full page
            // pinX and pinY set to 0 to start at top‑left corner
            page.AddText(0, 0, pageWidth, pageHeight, watermarkText, fontName, fontColor, fontSizeInches);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Compare file sizes
        long originalSize = new FileInfo(inputPath).Length;
        long newSize = new FileInfo(outputPath).Length;
        long sizeIncrease = newSize - originalSize;

        // Verify the size increase does not exceed the limit
        if (sizeIncrease > sizeLimit)
        {
            Console.Error.WriteLine($"File size increase ({sizeIncrease} bytes) exceeds the limit of {sizeLimit} bytes.");
            // Optionally, throw to indicate failure
            throw new Exception("Watermark caused excessive file size growth.");
        }
        else
        {
            Console.WriteLine($"Watermark added successfully. Size increase: {sizeIncrease} bytes (limit: {sizeLimit} bytes).");
        }
    }
}