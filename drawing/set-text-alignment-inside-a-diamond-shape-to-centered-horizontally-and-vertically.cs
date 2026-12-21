using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new diagram instance
            Diagram diagram = new Diagram();

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                diagram.Pages.Add(new Page());
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Define points that form a diamond shape (flat double array)
            double[] points = new double[]
            {
                2, 0,   // Point 1
                4, 2,   // Point 2
                2, 4,   // Point 3
                0, 2,   // Point 4
                2, 0    // Close the polygon back to Point 1
            };

            // Draw the diamond shape on the page
            long shapeId = page.DrawPolyline(points);

            // Retrieve the created shape
            Shape shape = page.Shapes.GetShape(shapeId);

            // Add text to the shape
            shape.Text.Value.Add(new Txt("Centered Text"));

            // Center the text block within the shape
            shape.TextXForm.TxtPinX.Value = shape.XForm.Width.Value / 2;
            shape.TextXForm.TxtPinY.Value = shape.XForm.Height.Value / 2;

            // Set vertical alignment to middle
            shape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;

            // Set horizontal alignment to center for each paragraph
            for (int i = 0; i < shape.Paras.Count; i++)
            {
                shape.Paras[i].HorzAlign.Value = HorzAlignValue.Center;
            }

            // Save the diagram to a VSDX file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}