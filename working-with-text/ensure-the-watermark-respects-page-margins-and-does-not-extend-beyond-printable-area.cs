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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page to add a watermark within printable margins
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Retrieve page margins (in inches)
                double leftMargin = page.PageSheet.PrintProps.PageLeftMargin.Value;
                double rightMargin = page.PageSheet.PrintProps.PageRightMargin.Value;
                double topMargin = page.PageSheet.PrintProps.PageTopMargin.Value;
                double bottomMargin = page.PageSheet.PrintProps.PageBottomMargin.Value;

                // Calculate printable area
                double printableWidth = pageWidth - leftMargin - rightMargin;
                double printableHeight = pageHeight - topMargin - bottomMargin;

                // Define watermark properties
                string watermarkText = "CONFIDENTIAL";
                string fontName = "Calibri";
                string fontColor = "#A5A5A5"; // Light gray
                double fontSize = 0.25; // In inches

                // Position the watermark to start at the printable area's lower‑left corner
                double pinX = leftMargin;
                double pinY = bottomMargin;

                // Add the watermark text covering the printable area
                page.AddText(pinX, pinY, printableWidth, printableHeight, watermarkText, fontName, fontColor, fontSize);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}