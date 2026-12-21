using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load diagram and export to CSV
        try
        {
            Diagram diagram = new Diagram(inputPath);
            diagram.Save(outputPath, SaveFileFormat.Csv);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram export: {ex.Message}");
            return;
        }

        // Verify that the generated CSV contains the required header row
        try
        {
            if (!File.Exists(outputPath))
            {
                Console.Error.WriteLine($"CSV file was not created: {outputPath}");
                return;
            }

            string[] lines = File.ReadAllLines(outputPath);
            if (lines.Length == 0)
            {
                Console.Error.WriteLine("CSV file is empty.");
                return;
            }

            string headerLine = lines[0];
            // Check for required fields defined by the library specification
            bool hasApplication = headerLine.Contains("Application");
            bool hasCsvProducer = headerLine.Contains("CSV Producer");

            if (hasApplication && hasCsvProducer)
            {
                Console.WriteLine("CSV header verification passed.");
            }
            else
            {
                Console.Error.WriteLine("CSV header missing required fields.");
                if (!hasApplication) Console.Error.WriteLine("- Missing 'Application' field.");
                if (!hasCsvProducer) Console.Error.WriteLine("- Missing 'CSV Producer' field.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during CSV verification: {ex.Message}");
        }
    }
}