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
        // Output PNG file path
        string outputPath = "output.png";
        // Desired solid background color in hex format (e.g., "#FF0000" for red)
        string backgroundColor = "#FF0000";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create a new background page and add it to the diagram
                Page backgroundPage = new Page();
                diagram.Pages.Add(backgroundPage);

                // Mark the page as a background page
                backgroundPage.Background = BOOL.True;

                // Retrieve page dimensions (in inches) from the first foreground page
                // (Assuming at least one existing page)
                Page firstPage = diagram.Pages[0];
                double pageWidth = firstPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

                // Add a rectangle shape that covers the entire page on the background page
                // Use the built‑in "Rectangle" master to avoid ambiguity
                long shapeId = backgroundPage.AddShape(0, 0, pageWidth, pageHeight, "Rectangle");
                Shape bgShape = backgroundPage.Shapes.GetShape(shapeId);

                // Set the shape fill to a solid pattern and apply the specified color
                bgShape.Fill.FillPattern.Value = 1; // 1 = solid fill
                bgShape.Fill.FillForegnd.Value = backgroundColor;

                // Remove any outline by setting line pattern to none
                bgShape.Line.LinePattern.Value = LinePatternValue.None;

                // Send the shape to back so it appears behind other content
                bgShape.SendToBack();

                // Link each existing foreground page to the new background page
                foreach (Page page in diagram.Pages)
                {
                    // Skip the background page itself
                    if (page == backgroundPage) continue;
                    page.BackPage = backgroundPage;
                }

                // Configure PNG export options
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png)
                {
                    PageIndex = 0,   // Export the first page
                    PageCount = 1    // Export only one page
                };

                // Save the diagram as PNG with the specified background
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during processing: {ex.Message}");
        }
    }
}