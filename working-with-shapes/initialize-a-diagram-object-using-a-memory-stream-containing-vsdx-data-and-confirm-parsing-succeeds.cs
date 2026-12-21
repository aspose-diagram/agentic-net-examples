using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (VSDX) to be loaded into memory.
        string inputPath = "input.vsdx";

        // Verify the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Read the entire file into a byte array.
            byte[] fileBytes = File.ReadAllBytes(inputPath);

            // Initialize a memory stream with the VSDX data.
            using (MemoryStream ms = new MemoryStream(fileBytes))
            {
                // Load the diagram directly from the memory stream.
                using (Diagram diagram = new Diagram(ms))
                {
                    // Simple validation: ensure at least one page was loaded.
                    if (diagram.Pages.Count > 0)
                    {
                        Console.WriteLine("Diagram loaded successfully from memory stream.");
                    }
                    else
                    {
                        Console.Error.WriteLine("Diagram loaded but contains no pages.");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading or validation.
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}