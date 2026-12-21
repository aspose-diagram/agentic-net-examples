using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output PNG file path
        string outputPath = "output.png";

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page; add a new page if none exist
                if (diagram.Pages.Count == 0)
                {
                    // Determine the next page ID (start from 1)
                    int nextPageId = 1;
                    // Create a new page with the calculated ID
                    Page newPage = new Page(nextPageId);
                    // Add the new page to the diagram
                    diagram.Pages.Add(newPage);
                }

                // Reference the first (and only) page
                Page page = diagram.Pages[0];

                // Draw an oval (ellipse) on the page
                // Parameters: pinX, pinY, width, height (all in inches)
                long shapeId = page.DrawEllipse(2.0, 2.0, 4.0, 2.0);

                // Retrieve the created shape to modify its fill properties
                Shape ovalShape = page.Shapes.GetShape(shapeId);

                // Set fill pattern to solid (value 1)
                ovalShape.Fill.FillPattern.Value = 1;

                // Make the fill fully transparent (1.0 = 100% transparent)
                ovalShape.Fill.FillForegndTrans.Value = 1.0;

                // Prepare PNG export options
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);

                // Save the diagram as a PNG image
                diagram.Save(outputPath, saveOptions);
            }

            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}