using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Generate timestamped output CSV filename
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        string baseName = Path.GetFileNameWithoutExtension(inputPath);
        string outputPath = $"{baseName}_{timestamp}.csv";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Save the diagram as CSV with the timestamped filename
            diagram.Save(outputPath, SaveFileFormat.Csv);

            Console.WriteLine($"Diagram successfully saved to CSV: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion: {ex.Message}");
        }
    }
}