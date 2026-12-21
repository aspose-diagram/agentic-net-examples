using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output PDF path (used as a printable representation)
        string outputPath = "output.pdf";

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page to adjust margins based on page size
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Retrieve the current page
                Page page = diagram.Pages[i];

                // Get page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate margins as 5% of the respective dimensions
                double leftMargin = pageWidth * 0.05;
                double rightMargin = pageWidth * 0.05;
                double topMargin = pageHeight * 0.05;
                double bottomMargin = pageHeight * 0.05;

                // Set the printer margins for the page
                page.PageSheet.PrintProps.PageLeftMargin.Value = leftMargin;
                page.PageSheet.PrintProps.PageRightMargin.Value = rightMargin;
                page.PageSheet.PrintProps.PageTopMargin.Value = topMargin;
                page.PageSheet.PrintProps.PageBottomMargin.Value = bottomMargin;

                // Optionally set page orientation based on dimensions
                if (pageWidth > pageHeight)
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                }
                else
                {
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Portrait;
                }
            }

            // Save the diagram as PDF (printable format) with the updated margins
            diagram.Save(outputPath, SaveFileFormat.Pdf);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}