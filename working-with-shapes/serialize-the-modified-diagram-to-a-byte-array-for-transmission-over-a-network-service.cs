using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Variable to hold the serialized diagram bytes.
        byte[] diagramBytes;

        try
        {
            // Load the diagram within a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save the diagram to a memory stream in VSDX format.
                using (MemoryStream ms = new MemoryStream())
                {
                    diagram.Save(ms, SaveFileFormat.Vsdx);
                    diagramBytes = ms.ToArray();
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Output the size of the resulting byte array.
        Console.WriteLine($"Diagram serialized to byte array. Size: {diagramBytes.Length} bytes.");
    }
}