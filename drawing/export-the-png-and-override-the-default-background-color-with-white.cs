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
        // Output PNG file
        string outputPath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first (foreground) page
                Page foregroundPage = diagram.Pages[0];

                // Retrieve page dimensions (in inches)
                double pageWidth = foregroundPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = foregroundPage.PageSheet.PageProps.PageHeight.Value;

                // Create a new background page and mark it as a background page
                Page backgroundPage = new Page();
                diagram.Pages.Add(backgroundPage);
                backgroundPage.Background = BOOL.True;

                // Draw a rectangle that covers the entire page on the background page
                // DrawRectangle returns the shape ID of the created rectangle
                long rectShapeId = backgroundPage.DrawRectangle(0, 0, pageWidth, pageHeight);

                // Retrieve the rectangle shape to set its fill and line properties
                Shape backgroundRect = backgroundPage.Shapes.GetShape(rectShapeId);

                // Set solid white fill
                backgroundRect.Fill.FillPattern.Value = 1;               // Solid fill
                backgroundRect.Fill.FillBkgnd.Value = "#FFFFFF";         // White background color

                // Remove border by setting line pattern to None
                backgroundRect.Line.LinePattern.Value = LinePatternValue.None;

                // Link the foreground page to the new background page
                foregroundPage.BackPage = backgroundPage;

                // Configure PNG export options
                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                pngOptions.ExportHiddenPage = false; // Export only visible pages

                // Save the diagram as PNG with the overridden background
                diagram.Save(outputPath, pngOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}