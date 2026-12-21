using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Add a new page to the diagram
                Page page = new Page();
                diagram.Pages.Add(page);

                // Draw a centered circle (ellipse with equal width and height)
                // Center at (5,5) inches, radius 2 inches => bounds (3,3) to (7,7)
                double left = 3.0;
                double top = 3.0;
                double right = 7.0;
                double bottom = 7.0;
                page.DrawEllipse(left, top, right, bottom);

                // Save the diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}