using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the generated diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Add a window (required for a new diagram)
                Window window = new Window
                {
                    WindowType = WindowTypeValue.Drawing,
                    WindowState = WindowStateValue.Maximized,
                    WindowWidth = 1100,
                    WindowHeight = 700
                };
                diagram.Windows.Add(window);

                // ---------- Page 1 ----------
                Page page1 = new Page();
                page1.Name = "Page-1";
                diagram.Pages.Add(page1);

                // Define triangle points for page 1 (in inches)
                // Triangle vertices: (1,1), (5,1), (3,4)
                double[] triangle1Points = new double[]
                {
                    1, 1,   // Point 1
                    5, 1,   // Point 2
                    3, 4,   // Point 3
                    1, 1    // Close the polygon by returning to Point 1
                };

                // Draw the triangle on page 1 and retrieve its shape ID
                long shapeId1 = page1.DrawPolyline(triangle1Points);
                // Retrieve the shape object to set its fill color
                Shape triangleShape1 = page1.Shapes.GetShape(shapeId1);
                triangleShape1.Fill.FillPattern.Value = 1;          // Solid fill
                triangleShape1.Fill.FillForegnd.Value = "#FF0000"; // Red

                // ---------- Page 2 ----------
                Page page2 = new Page();
                page2.Name = "Page-2";
                diagram.Pages.Add(page2);

                // Define triangle points for page 2 (in inches)
                // Triangle vertices: (2,2), (6,2), (4,5)
                double[] triangle2Points = new double[]
                {
                    2, 2,   // Point 1
                    6, 2,   // Point 2
                    4, 5,   // Point 3
                    2, 2    // Close the polygon
                };

                // Draw the triangle on page 2 and retrieve its shape ID
                long shapeId2 = page2.DrawPolyline(triangle2Points);
                // Retrieve the shape object to set its fill color
                Shape triangleShape2 = page2.Shapes.GetShape(shapeId2);
                triangleShape2.Fill.FillPattern.Value = 1;          // Solid fill
                triangleShape2.Fill.FillForegnd.Value = "#00FF00"; // Green

                // Save the diagram to VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}