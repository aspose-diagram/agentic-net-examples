using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            Diagram diagram = new Diagram();

            // Use the first page (Visio creates a default page).
            Page page = diagram.Pages[0];

            // Retrieve page dimensions (in inches).
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // Define rectangle size (in inches).
            double rectWidth = 1.0;
            double rectHeight = 0.5;

            // Calculate equal horizontal spacing.
            double spacing = (pageWidth - 3 * rectWidth) / 4.0;

            // Vertical position (center of the page).
            double centerY = pageHeight / 2.0;

            // Compute center X positions for the three rectangles.
            double firstCenterX = spacing + rectWidth / 2.0;
            double secondCenterX = spacing * 2.0 + rectWidth * 1.5;
            double thirdCenterX = spacing * 3.0 + rectWidth * 2.5;

            // Helper to draw a centered rectangle.
            void DrawCenteredRectangle(double centerX, double centerY)
            {
                // DrawRectangle expects (pinX, pinY, width, height).
                page.DrawRectangle(centerX, centerY, rectWidth, rectHeight);
            }

            // Draw the three rectangles with equal spacing.
            DrawCenteredRectangle(firstCenterX, centerY);
            DrawCenteredRectangle(secondCenterX, centerY);
            DrawCenteredRectangle(thirdCenterX, centerY);

            // Save the diagram to the specified output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}