using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        // New margin values (in inches)
        double newLeftMargin = 0.5;
        double newRightMargin = 0.5;
        double newTopMargin = 0.5;
        double newBottomMargin = 0.5;

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page
                Page page = diagram.Pages[0];

                // Retrieve current page dimensions
                double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                // Retrieve current margins from PrintProps
                double oldLeftMargin = page.PageSheet.PrintProps.PageLeftMargin.Value;
                double oldRightMargin = page.PageSheet.PrintProps.PageRightMargin.Value;
                double oldTopMargin = page.PageSheet.PrintProps.PageTopMargin.Value;
                double oldBottomMargin = page.PageSheet.PrintProps.PageBottomMargin.Value;

                // Compute usable drawing area before and after margin change
                double oldUsableWidth = pageWidth - oldLeftMargin - oldRightMargin;
                double oldUsableHeight = pageHeight - oldTopMargin - oldBottomMargin;

                double newUsableWidth = pageWidth - newLeftMargin - newRightMargin;
                double newUsableHeight = pageHeight - newTopMargin - newBottomMargin;

                // Determine uniform scaling factor to keep shapes proportional
                double scaleX = newUsableWidth / oldUsableWidth;
                double scaleY = newUsableHeight / oldUsableHeight;
                double scale = Math.Min(scaleX, scaleY);

                // Apply new margin values to the page (PrintProps)
                page.PageSheet.PrintProps.PageLeftMargin.Value = newLeftMargin;
                page.PageSheet.PrintProps.PageRightMargin.Value = newRightMargin;
                page.PageSheet.PrintProps.PageTopMargin.Value = newTopMargin;
                page.PageSheet.PrintProps.PageBottomMargin.Value = newBottomMargin;

                // Resize and reposition each shape proportionally
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Original position
                    double oldPinX = shape.XForm.PinX.Value;
                    double oldPinY = shape.XForm.PinY.Value;

                    // Compute new position relative to new margins
                    double newPinX = newLeftMargin + (oldPinX - oldLeftMargin) * scale;
                    double newPinY = newTopMargin + (oldPinY - oldTopMargin) * scale;

                    // Apply new position
                    shape.XForm.PinX.Value = newPinX;
                    shape.XForm.PinY.Value = newPinY;

                    // Scale width and height
                    shape.XForm.Width.Value *= scale;
                    shape.XForm.Height.Value *= scale;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}