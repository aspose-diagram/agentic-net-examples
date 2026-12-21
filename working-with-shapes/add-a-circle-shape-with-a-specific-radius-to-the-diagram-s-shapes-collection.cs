using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the resulting diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram
            Diagram diagram = new Diagram();

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                // Add a new blank page to the diagram
                diagram.Pages.Add(new Page());
            }

            // Get the active page where the shape will be added
            Page page = diagram.ActivePage;

            // Define the radius of the circle
            double radius = 2.0;
            double diameter = radius * 2.0;

            // Define the center position of the circle
            double pinX = 5.0;
            double pinY = 5.0;

            // Draw a circle (ellipse with equal width and height) on the page
            long shapeId = page.DrawEllipse(pinX, pinY, diameter, diameter);

            // Retrieve the created shape (optional, shown for completeness)
            Shape circleShape = page.Shapes.GetShape(shapeId);

            // Save the diagram with the new circle shape
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}