using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from a byte array
            byte[] inputBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream inputStream = new MemoryStream(inputBytes))
            using (Diagram diagram = new Diagram(inputStream))
            {
                // Retrieve the first page (index 0)
                Page page = diagram.Pages[0];

                // Add a rectangle shape to the page using the "Rectangle" master
                // Parameters: pinX, pinY, width, height, masterName, pageIndex
                long shapeId = diagram.AddShape(5.0, 5.0, 2.0, 1.0, "Rectangle", 0);
                Shape shape = page.Shapes.GetShape(shapeId);

                // Update the shape's text
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Hello from byte array"));

                // Save the modified diagram to a memory stream (byte array)
                using (MemoryStream outputStream = new MemoryStream())
                {
                    diagram.Save(outputStream, SaveFileFormat.Vsdx);
                    byte[] outputBytes = outputStream.ToArray();

                    // Write the resulting byte array to the output file
                    File.WriteAllBytes(outputPath, outputBytes);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}