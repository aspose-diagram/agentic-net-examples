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
        // Output image file
        string outputPath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Process each page to add a light gray background rectangle
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page dimensions (in inches)
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Calculate rectangle position (centered on page)
                double pinX = pageWidth / 2.0;
                double pinY = pageHeight / 2.0;
                double rectWidth = pageWidth;
                double rectHeight = pageHeight;

                // Add a rectangle shape that spans the whole page
                long rectShapeId = page.DrawRectangle(pinX, pinY, rectWidth, rectHeight);

                // Retrieve the shape object to set its fill properties
                Shape rectShape = page.Shapes.GetShape(rectShapeId);
                // Set solid fill pattern
                rectShape.Fill.FillPattern.Value = 1; // Solid fill
                // Set light gray color (hex code #D3D3D3)
                rectShape.Fill.FillForegnd.Value = "#D3D3D3";

                // Optionally, remove outline by setting line pattern to none (0)
                rectShape.Line.LinePattern.Value = 0;
            }

            // Prepare image save options (PNG format)
            ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
            // Export only the first page (adjust as needed)
            saveOptions.PageIndex = 0;
            saveOptions.PageCount = 1;

            // Save the diagram as an image
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}