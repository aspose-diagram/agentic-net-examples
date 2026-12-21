using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block.
            using (Diagram diagram = new Diagram())
            {
                // Ensure the diagram has exactly five pages.
                while (diagram.Pages.Count < 5)
                {
                    // Create a new blank page and add it to the collection.
                    Page newPage = new Page();
                    diagram.Pages.Add(newPage);
                }

                // Base circle parameters (center position and diameter).
                double basePinX = 2.0;   // X coordinate of the circle's center.
                double basePinY = 2.0;   // Y coordinate of the circle's center.
                double diameter = 1.0;   // Width and height (circle).

                // Duplicate the circle on each page with a unique offset.
                for (int i = 0; i < 5; i++)
                {
                    // Calculate offset for the current page.
                    double offsetX = i * 2.0;
                    double offsetY = i * 2.0;

                    // Retrieve the current page.
                    Page page = diagram.Pages[i];

                    // Draw the circle (ellipse with equal width and height) at the offset position.
                    // DrawEllipse returns the shape ID (long), which we ignore here.
                    page.DrawEllipse(basePinX + offsetX, basePinY + offsetY, diameter, diameter);
                }

                // Save the diagram to the specified output file in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}