using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Read the entire file into a byte array.
            byte[] fileBytes = File.ReadAllBytes(inputPath);

            // Load the diagram from a memory stream.
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            using (Diagram diagram = new Diagram(memoryStream))
            {
                // Save the diagram to the output path in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram successfully loaded from memory and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}