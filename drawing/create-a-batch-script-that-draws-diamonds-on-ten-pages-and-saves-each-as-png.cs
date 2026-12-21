using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Output folder for PNG files
        string outputFolder = "output";

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Add ten pages and draw a diamond on each page
                for (int i = 0; i < 10; i++)
                {
                    // Create a new page and add it to the diagram
                    Page page = new Page();
                    diagram.Pages.Add(page);

                    // Define the remaining vertices of the diamond (excluding the first two points)
                    PointF[] remainingPoints = new PointF[]
                    {
                        new PointF(5, 6), // bottom
                        new PointF(4, 5), // left
                        new PointF(5, 4)  // back to top to close the shape
                    };

                    // Draw the diamond using the overload that accepts two start points and a PointF array
                    // The first point (5,4) is the top vertex, the second point (6,5) is the right vertex
                    page.DrawPolyline(5, 4, 6, 5, remainingPoints);
                }

                // Export each page as a separate PNG file
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure image save options for a single page
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    saveOptions.PageIndex = i;
                    saveOptions.PageCount = 1;

                    // Build output file path
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");

                    // Save the specific page as PNG
                    diagram.Save(outputPath, saveOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}