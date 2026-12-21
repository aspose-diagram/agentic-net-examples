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
            // Load the source Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first (foreground) page
            Page foregroundPage = diagram.Pages[0];

            // Retrieve page dimensions to size the background rectangle
            double pageWidth = foregroundPage.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = foregroundPage.PageSheet.PageProps.PageHeight.Value;

            // Create a new background page
            Page backgroundPage = new Page();
            // Mark the page as a background page
            backgroundPage.Background = BOOL.True;

            // Draw a full‑page rectangle on the background page
            long bgRectId = backgroundPage.DrawRectangle(0, 0, pageWidth, pageHeight);
            Shape bgRect = backgroundPage.Shapes.GetShape(bgRectId);
            // Set solid fill pattern
            bgRect.Fill.FillPattern.Value = 1;
            // Set light gray fill color (#D3D3D3)
            bgRect.Fill.FillForegnd.Value = "#D3D3D3";

            // Add the background page to the diagram
            diagram.Pages.Add(backgroundPage);

            // Link the foreground page to the background page
            foregroundPage.BackPage = backgroundPage;

            // ----- Draw shapes on the foreground page -----

            // Draw a rectangle
            long rectId = foregroundPage.DrawRectangle(1, 1, 2, 2);
            Shape rectShape = foregroundPage.Shapes.GetShape(rectId);
            rectShape.Fill.FillPattern.Value = 1;
            rectShape.Fill.FillForegnd.Value = "#ADD8E6"; // light blue fill

            // Draw an ellipse
            long ellipseId = foregroundPage.DrawEllipse(4, 1, 2, 1);
            Shape ellipseShape = foregroundPage.Shapes.GetShape(ellipseId);
            ellipseShape.Fill.FillPattern.Value = 1;
            ellipseShape.Fill.FillForegnd.Value = "#90EE90"; // light green fill

            // Draw a triangle using a polyline (closed shape)
            double[] trianglePoints = new double[] { 7, 1, 8, 3, 6, 3, 7, 1 };
            long triangleId = foregroundPage.DrawPolyline(trianglePoints);
            Shape triangleShape = foregroundPage.Shapes.GetShape(triangleId);
            triangleShape.Fill.FillPattern.Value = 1;
            triangleShape.Fill.FillForegnd.Value = "#FFB6C1"; // light pink fill

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}