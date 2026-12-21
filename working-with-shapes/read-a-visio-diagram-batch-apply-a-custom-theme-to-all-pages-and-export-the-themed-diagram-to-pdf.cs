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
        // Output PDF file path
        string outputPdfPath = "output.pdf";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages and apply a preset theme as a substitute for a custom theme
                // (Aspose.Diagram does not support custom themes directly)
                foreach (Page page in diagram.Pages)
                {
                    // Apply the Bubble preset theme to the page
                    page.PresetTheme = PresetThemeValue.Bubble;
                    // Apply a variant of the preset theme
                    page.PresetThemeVariant = PresetThemeVariantValue.Variant1;
                }

                // Configure PDF save options
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                // Explicitly set the format tracker
                pdfOptions.SaveFormat = SaveFileFormat.Pdf;
                // Enable text compression to reduce file size
                pdfOptions.TextCompression = PdfTextCompression.Flate;
                // Set high resolution for raster images embedded in the PDF
                pdfOptions.HorizontalResolution = 300;
                pdfOptions.VerticalResolution = 300;
                // Set JPEG quality for raster images (100 = best quality)
                pdfOptions.JpegQuality = 100;

                // Save the themed diagram as a PDF
                diagram.Save(outputPdfPath, pdfOptions);
            }

            Console.WriteLine($"The diagram was successfully themed and exported to PDF: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}