using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output HTML file that will contain the inline SVG.
        string outputHtmlPath = "triangle.html";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page to draw on.
                Page page;
                if (diagram.Pages.Count > 0)
                {
                    page = diagram.Pages[0];
                }
                else
                {
                    // Add a new blank page if none exist.
                    page = new Page();
                    diagram.Pages.Add(page);
                }

                // Define the three vertices of the triangle (in inches).
                // The points are: (1,1), (5,1), (3,4) and back to (1,1) to close the shape.
                double[] trianglePoints = new double[]
                {
                    1.0, 1.0,   // Vertex 1
                    5.0, 1.0,   // Vertex 2
                    3.0, 4.0,   // Vertex 3
                    1.0, 1.0    // Close the shape
                };

                // Draw the triangle as a polyline on the page.
                page.DrawPolyline(trianglePoints);

                // Prepare SVG save options to export only the first page.
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.PageIndex = 0;
                // PageCount property is not available in this version; omit it.
                // Fit the SVG to the viewport (optional, but commonly desired).
                svgOptions.SVGFitToViewPort = true;

                // Export the diagram to SVG using a memory stream.
                using (MemoryStream svgStream = new MemoryStream())
                {
                    diagram.Save(svgStream, svgOptions);
                    svgStream.Position = 0;
                    string svgContent = new StreamReader(svgStream).ReadToEnd();

                    // Build a simple HTML page with the inline SVG.
                    string htmlContent = $"<html><head><meta charset=\"UTF-8\"><title>Triangle Diagram</title></head><body>{svgContent}</body></html>";

                    // Write the HTML file to disk.
                    File.WriteAllText(outputHtmlPath, htmlContent);
                }
            }

            Console.WriteLine($"HTML file with inline SVG has been created: {outputHtmlPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
