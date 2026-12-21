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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Export the diagram to CSV format
            diagram.Save(outputPath, SaveFileFormat.Csv);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram processing: {ex.Message}");
            return;
        }

        // Verify that the CSV file was created
        if (!File.Exists(outputPath))
        {
            Console.Error.WriteLine($"Failed to create CSV file: {outputPath}");
            return;
        }

        try
        {
            // Read all lines from the generated CSV
            string[] lines = File.ReadAllLines(outputPath);

            // Find the line that starts with "Application"
            string? applicationLine = null;
            foreach (string line in lines)
            {
                if (line.StartsWith("Application", StringComparison.OrdinalIgnoreCase))
                {
                    applicationLine = line;
                    break;
                }
            }

            if (applicationLine == null)
            {
                throw new Exception("Application field not found in CSV.");
            }

            // Split the line by comma to get the value
            string[] parts = applicationLine.Split(new[] { ',' }, 2);
            if (parts.Length < 2)
            {
                throw new Exception("Application field format is invalid.");
            }

            string actualValue = parts[1].Trim();

            // Expected default value set by Aspose.Diagram
            const string expectedValue = "Aspose.Diagram";

            // Compare the actual value with the expected default
            if (actualValue == expectedValue)
            {
                Console.WriteLine("Application field matches the default value.");
            }
            else
            {
                throw new Exception($"Application field mismatch. Expected: '{expectedValue}', Actual: '{actualValue}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during CSV validation: {ex.Message}");
        }
    }
}