using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist).
        string inputPath = "input.vsdx";
        // Output PNG file.
        string outputPath = "output.png";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Reference the first page.
                Page page = diagram.Pages[0];

                // Define the number of circles and their colors.
                int circleCount = 5;
                string[] colors = { "#FF0000", "#00FF00", "#0000FF", "#FFFF00", "#FF00FF" };
                double radius = 1.0;

                // Create circles with varying fill colors.
                for (int i = 0; i < circleCount; i++)
                {
                    // Position each circle horizontally.
                    double centerX = 2.0 + i * 3.0;
                    double centerY = 5.0;

                    // Draw a circle (ellipse with equal width and height).
                    long shapeId = page.DrawEllipse(centerX, centerY, radius * 2, radius * 2);

                    // Retrieve the created shape to modify its appearance.
                    Shape circleShape = page.Shapes.GetShape(shapeId);

                    // Set a solid fill pattern.
                    circleShape.Fill.FillPattern.Value = 1;

                    // Apply the fill foreground color based on the index.
                    circleShape.Fill.FillForegnd.Value = colors[i % colors.Length];
                }

                // Configure PNG export options.
                ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                saveOptions.PageIndex = 0;
                saveOptions.PageCount = 1;

                // Save the diagram as a PNG image.
                diagram.Save(outputPath, saveOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}