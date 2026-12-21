using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a using block to ensure proper disposal.
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // No modifications are required for this example.
                // Save the diagram to a memory stream for further processing.
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    try
                    {
                        diagram.Save(memoryStream, SaveFileFormat.Vsdx);
                        // Reset the stream position to the beginning.
                        memoryStream.Position = 0;
                        Console.WriteLine($"Diagram successfully saved to memory stream. Size: {memoryStream.Length} bytes.");
                        // The memoryStream can now be used for transmission or other processing.
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error saving diagram to memory stream: {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}