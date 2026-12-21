using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Convert 10 mm to inches (1 inch = 25.4 mm)
                double marginInches = 10.0 / 25.4;

                // Apply uniform margins to each page
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Set left, right, top, and bottom margins (values are in inches)
                    page.PageSheet.PrintProps.PageLeftMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageRightMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageTopMargin.Value = marginInches;
                    page.PageSheet.PrintProps.PageBottomMargin.Value = marginInches;
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;

                // Save the diagram as PDF
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}