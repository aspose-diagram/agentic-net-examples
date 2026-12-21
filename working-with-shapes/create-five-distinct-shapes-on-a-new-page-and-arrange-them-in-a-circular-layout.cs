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
            // Create a new blank diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Use the first (and only) page of the new diagram
                Page page = diagram.Pages[0];

                // Center of the circle and radius for layout
                double centerX = 5.0;
                double centerY = 5.0;
                double radius = 3.0;

                // Master names for distinct shapes
                string[] masterNames = new string[] { "Rectangle", "Ellipse", "Triangle", "Diamond", "Pentagon" };

                // Add five shapes positioned around a circle
                for (int i = 0; i < 5; i++)
                {
                    double angle = 2 * Math.PI * i / 5.0;
                    double pinX = centerX + radius * Math.Cos(angle);
                    double pinY = centerY + radius * Math.Sin(angle);
                    string masterName = masterNames[i % masterNames.Length];

                    // Add shape to the diagram; returns the shape ID
                    long shapeId = diagram.AddShape(pinX, pinY, masterName, 0);

                    // Retrieve the shape object using the ID
                    Shape shape = page.Shapes.GetShape(shapeId);

                    // Set shape text
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt($"Shape {i + 1}"));
                }

                // Save the diagram to the specified output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram created and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}