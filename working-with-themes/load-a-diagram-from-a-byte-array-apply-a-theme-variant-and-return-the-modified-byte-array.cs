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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram from byte array
            byte[] inputBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream inputStream = new MemoryStream(inputBytes))
            {
                using (Diagram diagram = new Diagram(inputStream))
                {
                    // Apply a preset theme variant to the first page
                    diagram.Pages[0].PresetThemeVariant = PresetThemeVariantValue.Variant1;

                    // Save the modified diagram to a memory stream
                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        diagram.Save(outputStream, SaveFileFormat.Vsdx);
                        byte[] outputBytes = outputStream.ToArray();

                        // Write the modified byte array to the output file
                        File.WriteAllBytes(outputPath, outputBytes);
                        Console.WriteLine($"Modified diagram saved, size: {outputBytes.Length} bytes");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}