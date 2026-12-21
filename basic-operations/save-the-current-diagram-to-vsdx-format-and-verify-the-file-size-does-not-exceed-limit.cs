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

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define a size limit (e.g., 5 MB).
        long sizeLimitBytes = 5 * 1024 * 1024;

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Save the diagram to VSDX format.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading or saving.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Verify the saved file size does not exceed the limit.
        if (File.Exists(outputPath))
        {
            long fileSize = new FileInfo(outputPath).Length;
            if (fileSize > sizeLimitBytes)
            {
                Console.Error.WriteLine($"Saved file size ({fileSize} bytes) exceeds the limit of {sizeLimitBytes} bytes.");
            }
            else
            {
                Console.WriteLine($"File saved successfully. Size: {fileSize} bytes.");
            }
        }
        else
        {
            Console.Error.WriteLine($"Failed to create output file: {outputPath}");
        }
    }
}