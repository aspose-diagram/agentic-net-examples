using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new blank diagram.
            using (Diagram diagram = new Diagram())
            {
                // Access the first (default) page.
                Page page = diagram.Pages[0];

                // Draw an oval (ellipse) shape on the page.
                // Parameters: pinX, pinY, width, height (in inches).
                long ovalShapeId = page.DrawEllipse(2.0, 2.0, 1.5, 1.0);

                // Retrieve the shape object using its ID.
                Shape ovalShape = page.Shapes.GetShape(ovalShapeId);

                // Set the rotation angle of the oval to 30 degrees.
                ovalShape.XForm.Angle.Value = 30.0;

                // Save the modified diagram to the output file.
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