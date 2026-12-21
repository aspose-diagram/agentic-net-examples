using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page to work with
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Get the first (foreground) page
                Page foregroundPage = diagram.Pages[0];

                // Determine a new unique page ID for the background page
                int maxPageId = 0;
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxPageId)
                        maxPageId = p.ID;
                }

                // Create a new background page and mark it as a background
                Page backgroundPage = new Page();
                backgroundPage.ID = maxPageId + 1;
                backgroundPage.Name = "BackgroundPage";
                backgroundPage.Background = BOOL.True;

                // Add the background page to the diagram
                diagram.Pages.Add(backgroundPage);

                // Retrieve page dimensions from the foreground page
                double pageWidth = foregroundPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = foregroundPage.PageSheet.PageProps.PageHeight.Value;

                // Add a full‑page rectangle shape to the background page
                double pinX = pageWidth / 2.0;
                double pinY = pageHeight / 2.0;
                long bgShapeId = backgroundPage.AddShape(pinX, pinY, pageWidth, pageHeight, "Rectangle", false);
                Shape bgShape = backgroundPage.Shapes.GetShape(bgShapeId);

                // Set the rectangle's fill to a light gray color (#D3D3D3) and solid fill pattern
                bgShape.Fill.FillPattern.Value = 1; // Solid fill
                bgShape.Fill.FillForegnd.Value = "#D3D3D3";

                // Remove the border line
                bgShape.Line.LinePattern.Value = LinePatternValue.None;

                // Link the foreground page to the background page
                foregroundPage.BackPage = backgroundPage;

                // ----- Add additional shapes after background is set -----
                // Example: add a simple rectangle shape on the foreground page
                double shapePinX = pageWidth / 4.0;
                double shapePinY = pageHeight / 4.0;
                double shapeWidth = pageWidth / 2.0;
                double shapeHeight = pageHeight / 2.0;
                long shapeId = foregroundPage.AddShape(shapePinX, shapePinY, shapeWidth, shapeHeight, "Rectangle", false);
                Shape shape = foregroundPage.Shapes.GetShape(shapeId);

                // Set a distinct fill color for the foreground shape
                shape.Fill.FillPattern.Value = 1; // Solid fill
                shape.Fill.FillForegnd.Value = "#FFCC00";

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