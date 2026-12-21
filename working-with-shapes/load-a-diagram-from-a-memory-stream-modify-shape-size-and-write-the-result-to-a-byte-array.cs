using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (loaded into a memory stream)
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram from a memory stream
        Diagram diagram;
        try
        {
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream inputStream = new MemoryStream(fileBytes))
            {
                diagram = new Diagram(inputStream);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Modify the size of the first shape on the first page (if any)
        try
        {
            if (diagram.Pages.Count > 0 && diagram.Pages[0].Shapes.Count > 0)
            {
                Shape shape = diagram.Pages[0].Shapes[0];

                // Set new width and height (example values)
                double newWidth = 5.0;   // inches or document units
                double newHeight = 3.0;  // inches or document units

                shape.XForm.Width.Value = newWidth;
                shape.XForm.Height.Value = newHeight;
            }
            else
            {
                Console.Error.WriteLine("No shapes found to modify.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error modifying shape size: {ex.Message}");
            return;
        }

        // Save the modified diagram to a byte array
        byte[] outputBytes;
        try
        {
            using (MemoryStream outputStream = new MemoryStream())
            {
                diagram.Save(outputStream, SaveFileFormat.Vsdx);
                outputBytes = outputStream.ToArray();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram to byte array: {ex.Message}");
            return;
        }

        // Example usage of the resulting byte array (write its length)
        Console.WriteLine($"Diagram saved to byte array. Size: {outputBytes.Length} bytes.");
    }
}