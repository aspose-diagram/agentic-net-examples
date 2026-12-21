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

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Export the diagram to CSV format
            diagram.Save(outputPath, SaveFileFormat.Csv);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram conversion: {ex.Message}");
            return;
        }

        // Verify that the CSV file was created
        if (!File.Exists(outputPath))
        {
            Console.Error.WriteLine($"CSV output file was not created: {outputPath}");
            return;
        }

        try
        {
            // Read all lines from the CSV file
            string[] lines = File.ReadAllLines(outputPath);

            // Ensure the file has at least one line (the header row)
            if (lines.Length == 0)
            {
                throw new Exception("CSV file is empty.");
            }

            // Split the first line into individual column headers
            string[] headers = lines[0].Split(',');

            // Define the expected column headers (adjust as needed)
            string[] expectedHeaders = new[] { "Shape ID", "Shape Name", "Shape Type", "Text" };

            // Verify that the first header matches the expected first column
            if (headers.Length == 0 || !string.Equals(headers[0].Trim(), expectedHeaders[0], StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception($"Unexpected first CSV header. Expected '{expectedHeaders[0]}', but found '{(headers.Length > 0 ? headers[0] : "none")}'.");
            }

            // Optionally verify the rest of the expected headers are present in order
            for (int i = 0; i < expectedHeaders.Length && i < headers.Length; i++)
            {
                if (!string.Equals(headers[i].Trim(), expectedHeaders[i], StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception($"CSV header mismatch at position {i + 1}. Expected '{expectedHeaders[i]}', but found '{headers[i]}'.");
                }
            }

            Console.WriteLine("CSV header verification succeeded.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during CSV verification: {ex.Message}");
        }
    }
}