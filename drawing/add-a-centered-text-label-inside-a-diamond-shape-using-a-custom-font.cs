using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the output Visio file path
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Get the active page where the shape will be added
                Page page = diagram.ActivePage;

                // Define points for a diamond shape (flat double array: x1, y1, x2, y2, ...)
                double[] diamondPoints = new double[]
                {
                    2, 1,   // top
                    3, 2,   // right
                    2, 3,   // bottom
                    1, 2,   // left
                    2, 1    // close the shape
                };

                // Draw the diamond polyline; returns the shape ID
                long shapeId = page.DrawPolyline(diamondPoints);

                // Retrieve the shape object using the ID
                Shape shape = page.Shapes.GetShape(shapeId);

                // Clear any existing text and add the centered label
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Centered Label"));

                // Ensure there is at least one paragraph for alignment
                if (shape.Paras.Count == 0)
                {
                    shape.Paras.Add(new Para());
                }

                // Set horizontal alignment of the paragraph to center
                shape.Paras[0].HorzAlign.Value = HorzAlignValue.Center;

                // Set vertical alignment of the text block to middle
                shape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;

                // Position the text block at the center of the diamond shape
                shape.TextXForm.TxtPinX.Value = shape.XForm.Width.Value / 2.0;
                shape.TextXForm.TxtPinY.Value = shape.XForm.Height.Value / 2.0;

                // Add a character run to set custom font properties
                Aspose.Diagram.Char ch = new Aspose.Diagram.Char();
                shape.Chars.Add(ch);
                ch.IX = 0; // character index
                ch.FontName.Value = "CustomFont"; // custom font name
                ch.Color.Value = "#0000FF"; // blue color
                ch.Size.Value = 12.0 / 72.0; // 12 pt (converted to inches)

                // Save the diagram to VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}