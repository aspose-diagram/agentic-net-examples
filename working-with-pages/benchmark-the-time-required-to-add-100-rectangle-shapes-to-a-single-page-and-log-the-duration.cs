using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (must exist)
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output Visio file
        string outputPath = "output.vsdx";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Get the first page (assumes at least one page exists)
                Page page = diagram.Pages[0];

                // Start timing the shape addition
                Stopwatch sw = Stopwatch.StartNew();

                // Add 100 rectangle shapes
                for (int i = 0; i < 100; i++)
                {
                    // Simple layout: offset each shape by 1.0 units
                    double pinX = 1.0 + i * 0.5;
                    double pinY = 1.0 + i * 0.5;

                    // Add a rectangle master shape; isCalculate set to false
                    long shapeId = page.AddShape(pinX, pinY, "Rectangle", false);

                    // Retrieve the shape if further customization is needed (optional)
                    Shape shape = page.Shapes.GetShape(shapeId);
                    // Example: set the shape's text to its index (optional)
                    shape.Text.Value.Clear();
                    shape.Text.Value.Add(new Txt($"Rect {i + 1}"));
                }

                // Stop timing
                sw.Stop();

                // Log the duration in milliseconds
                Console.WriteLine($"Time to add 100 rectangle shapes: {sw.ElapsedMilliseconds} ms");

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}