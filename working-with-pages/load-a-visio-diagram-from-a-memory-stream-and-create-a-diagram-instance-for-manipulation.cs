using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (will be loaded into a memory stream)
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Read the file bytes and create a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            {
                // Load the diagram from the memory stream
                using (Diagram diagram = new Diagram(memoryStream))
                {
                    // Example manipulation: output the number of pages in the diagram
                    Console.WriteLine($"Diagram loaded successfully. Page count: {diagram.Pages.Count}");
                    
                    // Additional manipulation can be performed here using the 'diagram' instance
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during loading or manipulation
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}