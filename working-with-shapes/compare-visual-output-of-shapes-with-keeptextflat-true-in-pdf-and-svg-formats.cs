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

        // Output files
        string outputPdfPath = "output.pdf";
        string outputSvgPath = "output.svg";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load diagram, enable KeepTextFlat, and export to PDF and SVG
        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Enable KeepTextFlat for all shapes in all pages
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        shape.ThreeDFormat.KeepTextFlat.Value = BOOL.True;
                    }
                }

                // Export to PDF with default font
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.DefaultFont = "Arial";
                diagram.Save(outputPdfPath, pdfOptions);

                // Export to SVG
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                diagram.Save(outputSvgPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing or export: {ex.Message}");
            return;
        }

        // Compare file sizes as a simple visual output check
        try
        {
            long pdfSize = new FileInfo(outputPdfPath).Length;
            long svgSize = new FileInfo(outputSvgPath).Length;

            Console.WriteLine($"PDF size: {pdfSize} bytes");
            Console.WriteLine($"SVG size: {svgSize} bytes");

            if (pdfSize == svgSize)
            {
                Console.WriteLine("The PDF and SVG files have the same size.");
            }
            else
            {
                Console.WriteLine("The PDF and SVG files differ in size.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during size comparison: {ex.Message}");
        }
    }
}